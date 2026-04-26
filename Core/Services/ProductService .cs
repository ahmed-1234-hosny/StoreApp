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
	public class ProductService : IProductService
	{
		private readonly IProductRepo _productRepo;
		public ProductService(IProductRepo productRepo)
		{
			_productRepo = productRepo;
		}

		public Task<IEnumerable<Product>> GetAllProductsAsync()
		=> _productRepo.GetAllAsync();


		public Task<IEnumerable<Product>> GetLowStockProductsAsync()
			=> _productRepo.GetLowStockAsync();


		public Task<Product?> GetProductByIdAsync(int id)
			=> _productRepo.GetByIdAsync(id);
		
		public async  Task AddProductAsync(Product product)
		{
			if (product.Quantity < 0)
				throw new InvalidOperationException("الكمية لا يمكن أن تكون سالبة.");

			if (product.SellPrice <= 0)
				throw new InvalidOperationException("سعر البيع يجب أن يكون أكبر من صفر.");

			await _productRepo.AddAsync(product);
		}
		public async Task UpdateProductAsync(Product product)
		{
			var existing = await _productRepo.GetByIdAsync(product.Id);

			if (existing == null)
			{
				throw new InvalidOperationException("المنتج غير موجود.");
			}

		    _productRepo.UpdateAsync(product);
		}
		public Task DeleteProductAsync(int id)
		=> _productRepo.DeleteAsync(id);
	}
}
