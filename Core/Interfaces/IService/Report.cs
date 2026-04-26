using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.IService
{
	public class DailyReportResult
	{
		public DateTime Date { get; set; }
		public int SalesCount { get; set; }
		public decimal SalesTotal { get; set; }
		public int PurchasesCount { get; set; }
		public decimal PurchasesTotal { get; set; }
		public decimal NetProfit { get; set; }
		public IEnumerable<SalesInvoice> SalesInvoices { get; set; } = [];
		public IEnumerable<PurchaseInvoice> PurchaseInvoices { get; set; } = [];
	}
	public interface IdailyReportService
	{
		Task<DailyReportResult> GetDailyReportAsync(DateTime date);
	}
}
