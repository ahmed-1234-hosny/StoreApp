using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
	public class SalesInvoice
	{
		public int Id { get; set; }
		public string InvoiceNumber { get; set; } = string.Empty;  // SAL-0001
		public DateTime Date { get; set; }
		public int UserId { get; set; }
		public string? CustomerName { get; set; }
		public decimal DiscountPercent { get; set; }   // النسبة المئوية
		public decimal DiscountAmount { get; set; }    // القيمة بالجنيه
		public decimal Subtotal { get; set; }          // قبل الخصم
		public decimal Total { get; set; }             // بعد الخصم
		public string? Notes { get; set; }

		// Navigation
		public User User { get; set; } = null!;
		public ICollection<SalesItem> Items { get; set; } = [];
	}
}
