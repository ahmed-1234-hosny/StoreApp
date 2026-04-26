using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
	public class PurchaseItem
	{
		public int Id { get; set; }
		public int PurchaseInvoiceId { get; set; }
		public int ProductId { get; set; }
		public int Quantity { get; set; }
		public decimal UnitCost { get; set; }
		public decimal TotalCost => Quantity * UnitCost;

		// Navigation
		public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
		public Product Product { get; set; } = null!;
	}
}
