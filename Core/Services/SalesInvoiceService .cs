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
	public class SalesInvoiceService:ISalesInvoiceService
	{
		private readonly IProductRepo _productRepo;
		private readonly ISalesInvoiceRepo _salesRepo;
		public SalesInvoiceService(IProductRepo productRepo, ISalesInvoiceRepo salesRepo)
		{
			_productRepo = productRepo;
			_salesRepo = salesRepo;
		}
		public Task<IEnumerable<SalesInvoice>> GetAllAsync()
	   => _salesRepo.GetAllAsync();

		public Task<IEnumerable<SalesInvoice>> GetByDateAsync(DateTime date)
			=> _salesRepo.GetByDateAsync(date);

		public Task<SalesInvoice?> GetByIdAsync(int id)
			=> _salesRepo.GetByIdWithItemAsync(id);

		public async Task<SalesInvoice?> CreateInvoiceAsync(SalesInvoice invoice)
		{
			// 1.  detrmine for quantity
			foreach (var item in invoice.Items)
			{
				var product = await _productRepo.GetByIdAsync(item.ProductId)
					?? throw new InvalidOperationException($"المنتج غير موجود.");

				if (product.Quantity < item.Quantity)
					throw new InvalidOperationException(
						$"الكمية غير كافية للمنتج: {product.Name}. " +
						$"المتاح: {product.Quantity}, المطلوب: {item.Quantity}");
			}

			// 2.  generate invoice numper 
			invoice.InvoiceNumber = await _salesRepo.GenerateInvoiceNumberAsync();
			invoice.Date = DateTime.Now;

			// 3.  determine total
			invoice.Subtotal = invoice.Items.Sum(item => item.Quantity * item.UnitPrice);

			// الخصم — لو دخل نسبة احسب القيمة، ولو دخل قيمة احسب النسبة
			if (invoice.DiscountPercent > 0)
				invoice.DiscountAmount = invoice.Subtotal * (invoice.DiscountPercent / 100);
			else if (invoice.DiscountAmount > 0 && invoice.Subtotal > 0)
				invoice.DiscountPercent = (invoice.DiscountAmount / invoice.Subtotal) * 100;

			invoice.Total = invoice.Subtotal - invoice.DiscountAmount;

			// 4.  save invoice
			await _salesRepo.AddAsync(invoice);

			// 5. خصم الكميات 
			foreach (var item in invoice.Items)
			{
				var product = await _productRepo.GetByIdAsync(item.ProductId)!;
				product.Quantity -= item.Quantity;
				await _productRepo.UpdateAsync(product);
			}

			return invoice;
		}

	}
}
