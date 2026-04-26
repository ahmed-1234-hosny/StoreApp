using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
	public class PurchaseInvoice
	{
		public int Id { get; set; }
		public string InvoiceNumber { get; set; } = string.Empty;  // PUR-0001
		public DateTime Date { get; set; }
		public string? SupplierName { get; set; }
		public string? Notes { get; set; }
		public decimal TotalCost { get; set; }

		// Navigation
		public ICollection<PurchaseItem> Items { get; set; } = [];
	}
}
