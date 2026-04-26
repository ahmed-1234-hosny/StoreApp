using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.IService
{
	public interface IPurchaseInvoicService
	{
		Task<IEnumerable<PurchaseInvoice>> GetAllAsync();
		Task<IEnumerable<PurchaseInvoice>> GetByDateAsync(DateTime date);
		Task<PurchaseInvoice?> GetByIdAsync(int id);

		//هتحفظ في المخزون تلقائي
		Task<PurchaseInvoice> CreateInvoiceAsync(PurchaseInvoice invoice);
	}
}
