using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.IService
{
	public interface ISalesInvoiceService
	{
		Task<IEnumerable<SalesInvoice>> GetAllAsync();
		Task<IEnumerable<SalesInvoice>> GetByDateAsync(DateTime date);
		Task<SalesInvoice?> GetByIdAsync(int id);

		//هتنقص من المخزون 
		Task<SalesInvoice?> CreateInvoiceAsync(SalesInvoice invoice);
	}
}
