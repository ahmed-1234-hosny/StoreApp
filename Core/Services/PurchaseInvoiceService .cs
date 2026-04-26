using Core.Interfaces.IRepo;
using Core.Interfaces.IService;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services
{
	public class PurchaseInvoiceService : IPurchaseInvoicService
	{
		private readonly IPurchaseInvoiceRepo _purchaseRepo;
		private readonly IProductRepo _productRepo;
		public PurchaseInvoiceService(IPurchaseInvoiceRepo purchaseRepo, IProductRepo productRepo)
		{
			_purchaseRepo = purchaseRepo;
			_productRepo = productRepo;
		}

		public Task<IEnumerable<PurchaseInvoice>> GetAllAsync()
			=> _purchaseRepo.GetAllAsync();

		public Task<IEnumerable<PurchaseInvoice>> GetByDateAsync(DateTime date)
			=> _purchaseRepo.GetByDateAsync(date);

		public Task<PurchaseInvoice?> GetByIdAsync(int id)
			=> _purchaseRepo.GetByIdWithItemAsync(id);

		public async Task<PurchaseInvoice> CreateInvoiceAsync(PurchaseInvoice invoice)
		{
			//1. Generate invoice number
			invoice.InvoiceNumber =await _purchaseRepo.GenerateInvoiceNumberAsync();
			invoice.Date=DateTime.Now;

			//2. determine total
			invoice.TotalCost=invoice.Items.Sum(i=>i.Quantity*i.UnitCost);

			//3. save invoice
			await _purchaseRepo.AddAsync(invoice);

			//4. update quantity
			foreach (var item in invoice.Items)
			{
				var product= await _productRepo.GetByIdAsync(item.ProductId);
				if(product == null)
					throw new InvalidOperationException($"المنتج غير موجود: {item.ProductId}");

				product.Quantity += item.Quantity;
				await _productRepo.UpdateAsync(product);
			}
			return invoice;
		}
	}
}
