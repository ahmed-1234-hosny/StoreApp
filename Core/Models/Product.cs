using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
	public class Product
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public ProductCategory Category { get; set; }
		public string? Description { get; set; }
		public int Quantity { get; set; }
		public decimal SellPrice { get; set; }
		public int ReorderLevel { get; set; } = 5;   // حد التنبيه
		public bool IsActive { get; set; } = true;

		// Navigation
		public ICollection<PurchaseItem> PurchaseItems { get; set; } = [];
		public ICollection<SalesItem> SalesItems { get; set; } = [];
	}
}
