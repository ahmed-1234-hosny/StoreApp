using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.IRepo
{
	public interface IPurchaseInvoiceRepo
	{
		Task<IEnumerable<PurchaseInvoice>> GetAllAsync();
		Task<IEnumerable<PurchaseInvoice>> GetByDateAsync(DateTime date);
		Task<PurchaseInvoice?> GetByIdWithItemAsync(int id);
		Task<string> GenerateInvoiceNumberAsync();
		Task AddAsync(PurchaseInvoice invoice);
	}
}
