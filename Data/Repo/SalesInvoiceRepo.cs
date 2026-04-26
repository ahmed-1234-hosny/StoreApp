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
	public class SalesInvoiceRepo:ISalesInvoiceRepo
	{
		private readonly StoreDBContext _context;
		public SalesInvoiceRepo(StoreDBContext context)
		{
			_context = context;
		}

		public async Task AddAsync(SalesInvoice invoice)
		{
			await _context.Sales.AddAsync(invoice);
			await _context.SaveChangesAsync();
		}

		public async Task<string> GenerateInvoiceNumberAsync()
		{
			// الحصول على آخر فاتورة مضافة
			// لو هنكبر السيستم بعدين هنحسن الجزء دا بحيث لو حصل ان في اثنين ضافو فاتورة في نفس الوقت
			var lastinvoic =await _context.Sales
				.OrderByDescending(s => s.Id)
				.FirstOrDefaultAsync();
			int nextNumber = (lastinvoic?.Id ?? 0) + 1;
			return $"SAL-{nextNumber:D4}";   // SAL-0001
		}

		public async Task<IEnumerable<SalesInvoice>> GetAllAsync()
		{
			return await _context.Sales
				.Include(g=>g.Items)
				.ThenInclude(i => i.Product)
				.Include(g => g.User)	
				.OrderByDescending(g => g.Date)
				.ToListAsync();
		}

		public async Task<IEnumerable<SalesInvoice>> GetByDateAsync(DateTime date)
		{
			return await _context.Sales
					   .Include(i => i.Items)
						   .ThenInclude(item => item.Product)
					   .Include(i => i.User)
					   .Where(i => i.Date.Date == date.Date)
					   .OrderByDescending(i => i.Date)
					   .ToListAsync();
		}

		public async Task<SalesInvoice?> GetByIdWithItemAsync(int id)
		{
			return await _context.Sales
				.Include(g => g.Items)
				.ThenInclude(i => i.Product)
				.Include(g => g.User)
				.FirstOrDefaultAsync(g => g.Id == id);
		}
	}
}
