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
	public class ProductRepo : IProductRepo
	{
		private readonly StoreDBContext _context;
		public ProductRepo(StoreDBContext context)
		{
			_context = context;
		}
		public async Task AddAsync(Product product)
		{
			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var product = await GetByIdAsync(id);
			if (product == null)
				throw new Exception("Product not found");
			product.IsActive = false; // Soft delete
			await _context.SaveChangesAsync();
		}

		public async Task<IEnumerable<Product>> GetAllAsync()
		{
			return await _context.Products
				.Where(x => x.IsActive)
				.OrderBy(x => x.Name)
				.ToListAsync();
		}

		public async Task<Product?> GetByIdAsync(int id)
		{
			return await _context.Products
				.Where(x => x.IsActive && x.Id == id)
				.FirstOrDefaultAsync();
		}

		public async Task<IEnumerable<Product>> GetLowStockAsync()
		{
			return await _context.Products
				.Where(x => x.IsActive && x.Quantity <= x.ReorderLevel)
				.OrderBy(x => x.Quantity)
				.ToListAsync();
		}

		public async Task UpdateAsync(Product product)
		{
		    _context.Products.Update(product);
			await _context.SaveChangesAsync();
		}
	}
}
