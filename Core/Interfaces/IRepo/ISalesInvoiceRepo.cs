using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.IRepo
{
	public interface ISalesInvoiceRepo
	{
		Task<IEnumerable<SalesInvoice>> GetAllAsync();
		Task<IEnumerable<SalesInvoice>> GetByDateAsync(DateTime date);
		Task<SalesInvoice?> GetByIdWithItemAsync(int id);
		Task<string> GenerateInvoiceNumberAsync();
		Task AddAsync(SalesInvoice invoice);
	}
}
