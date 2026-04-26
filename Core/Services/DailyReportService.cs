using Core.Interfaces.IRepo;
using Core.Interfaces.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services
{
	public class DailyReportService : IdailyReportService
	{
		private readonly IPurchaseInvoiceRepo _purchase;
		private readonly ISalesInvoiceRepo _sales;
		public DailyReportService(IPurchaseInvoiceRepo purchase, ISalesInvoiceRepo sales)
		{
			_purchase = purchase;
			_sales = sales;
		}
		public async Task<DailyReportResult> GetDailyReportAsync(DateTime date)
		{
			var sales=(await _sales.GetByDateAsync(date)).ToList();
			var purchases = (await _purchase.GetByDateAsync(date)).ToList();
			return new DailyReportResult
			{
				Date = date,
				SalesCount = sales.Count,
				SalesTotal = sales.Sum(s => s.Total),
				PurchasesCount = purchases.Count,
				PurchasesTotal = purchases.Sum(p => p.TotalCost),
				NetProfit = sales.Sum(s => s.Total) - purchases.Sum(p => p.TotalCost),
				SalesInvoices = sales,
				PurchaseInvoices = purchases

			};

		}
	}
}
