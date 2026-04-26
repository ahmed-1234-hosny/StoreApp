using Core.Interfaces.IRepo;
using Core.Models;
using Data.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repo
{
	public class PurchaseInvoiceRepo : IPurchaseInvoiceRepo
	{
		private readonly StoreDBContext _context;
		public PurchaseInvoiceRepo(StoreDBContext context)
		{
			_context = context;
		}
		public async Task AddAsync(PurchaseInvoice invoice)
		{
			await _context.Purchasements.AddAsync(invoice);
			await _context.SaveChangesAsync();
		}

		public async Task<string> GenerateInvoiceNumberAsync()
		{
			// بيجيب آخر رقم وبيزود عليه 1
			var last = await _context.Purchasements
				.OrderByDescending(i => i.Id)
				.FirstOrDefaultAsync();

			int nextNumber = (last?.Id ?? 0) + 1;
			return $"PUR-{nextNumber:D4}";   // PUR-0001
		}

		public async Task<IEnumerable<PurchaseInvoice>> GetAllAsync()
		{
			return await _context.Purchasements
				.Include(i => i.Items)
				.ThenInclude(item => item.Product)
				.ToListAsync();
		}

		public async Task<IEnumerable<PurchaseInvoice>> GetByDateAsync(DateTime date)
		{
			return await _context.Purchasements
			.Include(i => i.Items)
				.ThenInclude(item => item.Product)
			.Where(i => i.Date.Date == date.Date)
			.OrderByDescending(i => i.Date)
			.ToListAsync();
		}

		public async Task<PurchaseInvoice?> GetByIdWithItemAsync(int id)
		{
			return await _context.Purchasements
			.Include(i => i.Items)
				.ThenInclude(item => item.Product)
			.FirstOrDefaultAsync(i => i.Id == id);
		}
	}
}
