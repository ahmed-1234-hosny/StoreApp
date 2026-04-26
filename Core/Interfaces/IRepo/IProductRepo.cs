using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.IRepo
{
	public interface IProductRepo
	{
		Task<IEnumerable<Product>> GetAllAsync();
		Task<IEnumerable<Product>> GetLowStockAsync();
		Task<Product?> GetByIdAsync(int id);
		Task AddAsync(Product product);
		Task UpdateAsync(Product product);
		Task DeleteAsync(int id);
	}
}
