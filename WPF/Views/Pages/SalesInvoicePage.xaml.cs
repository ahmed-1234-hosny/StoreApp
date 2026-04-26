using Core.Interfaces.IService;
using Core.Models;
using StoreApp.UI.Helpers;
using StoreApp.UI.Views.Dialogs;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StoreApp.UI.Views.Pages
{
    public partial class SalesInvoicePage : Page
    {
		private readonly IProductService _productService;
		private readonly ISalesInvoiceService _salesService;
		private readonly SessionService _session;

		private List<Product> _allProducts = [];
		private Product? _selectedProduct;
		private readonly ObservableCollection<SalesItem> _items = [];

		public SalesInvoicePage(IProductService productService,
								ISalesInvoiceService salesService,
								SessionService session)
		{
			InitializeComponent();
			_productService = productService;
			_salesService = salesService;
			_session = session;

			GridItems.ItemsSource = _items;
			_items.CollectionChanged += (_, _) => UpdateTotals();
			Loaded += async (_, _) => await LoadProductsAsync();
		}

		private async Task LoadProductsAsync()
		{
			try
			{
				var all = await _productService.GetAllProductsAsync();
				_allProducts = all.Where(p => p.Quantity > 0).ToList();
			}
			catch (Exception ex)
			{
				ShowError($"خطأ في تحميل المنتجات: {ex.Message}");
			}
		}

		// ── Product Search (Editable ComboBox) ───────────────────────────

		private void CmbProducts_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
		{
			var txt = CmbProducts.Text.ToLower();

			// مش هنفلتر لو المستخدم اختار من القائمة بالفعل
			if (CmbProducts.SelectedItem is Product sel && sel.Name == CmbProducts.Text) return;

			CmbProducts.SelectedItem = null;
			_selectedProduct = null;
			TxtSelectedPrice.Text = "";

			if (string.IsNullOrEmpty(txt))
			{
				CmbProducts.ItemsSource = _allProducts;
			}
			else
			{
				CmbProducts.ItemsSource = _allProducts.Where(p => p.Name.ToLower().Contains(txt)).ToList();
			}

			// افتح الـ dropdown تلقائياً
			CmbProducts.IsDropDownOpen = true;
		}

		private void CmbProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (CmbProducts.SelectedItem is not Product product) return;
			_selectedProduct = product;
			TxtSelectedPrice.Text = $"سعر البيع: {product.SellPrice:N2} ج  |  المخزون: {product.Quantity}";
			TxtItemQty.Focus();
			TxtItemQty.SelectAll();
		}

		// ── Add / Remove Items ───────────────────────────────────────────

		private void BtnAddItem_Click(object sender, RoutedEventArgs e)
		{
			TxtError.Visibility = Visibility.Collapsed;

			if (_selectedProduct == null) { ShowError("اختر منتجاً من نتائج البحث أولاً"); return; }
			if (!int.TryParse(TxtItemQty.Text, out int qty) || qty <= 0) { ShowError("الكمية غير صحيحة"); return; }
			if (qty > _selectedProduct.Quantity) { ShowError($"الكمية المتاحة: {_selectedProduct.Quantity}"); return; }

			var existing = _items.FirstOrDefault(i => i.ProductId == _selectedProduct.Id);
			if (existing != null)
			{
				if (existing.Quantity + qty > _selectedProduct.Quantity)
				{ ShowError($"الكمية المتاحة: {_selectedProduct.Quantity}"); return; }

				var idx = _items.IndexOf(existing);
				_items[idx] = new SalesItem
				{
					ProductId = _selectedProduct.Id,
					Product = _selectedProduct,
					Quantity = existing.Quantity + qty,
					UnitPrice = _selectedProduct.SellPrice
				};
			}
			else
			{
				_items.Add(new SalesItem
				{
					ProductId = _selectedProduct.Id,
					Product = _selectedProduct,
					Quantity = qty,
					UnitPrice = _selectedProduct.SellPrice
				});
			}

			// reset search
			CmbProducts.Text = "";
			CmbProducts.SelectedItem = null;
			CmbProducts.ItemsSource = _allProducts;
			TxtSelectedPrice.Text = "";
			_selectedProduct = null;
			TxtItemQty.Text = "1";
			CmbProducts.Focus();
		}

		private void BtnRemoveItem_Click(object sender, RoutedEventArgs e)
		{
			if ((sender as Button)?.Tag is SalesItem item)
				_items.Remove(item);
		}

		// ── Totals ───────────────────────────────────────────────────────

		private void TxtDiscount_TextChanged(object sender, TextChangedEventArgs e) => UpdateTotals();

		private void UpdateTotals()
		{
			if (TxtSubtotal == null || TxtDiscountAmount == null || TxtTotal == null) return;

			var subtotal = _items.Sum(i => i.TotalPrice);
			decimal.TryParse(TxtDiscount.Text, out decimal discountPct);
			discountPct = Math.Clamp(discountPct, 0, 100);
			var discountAmount = subtotal * discountPct / 100;

			TxtSubtotal.Text = $"{subtotal:N2} ج";
			TxtDiscountAmount.Text = $"{discountAmount:N2} ج";
			TxtTotal.Text = $"{subtotal - discountAmount:N2} ج";
		}

		// ── Save ─────────────────────────────────────────────────────────

		private async void BtnSave_Click(object sender, RoutedEventArgs e)
		{
			TxtError.Visibility = Visibility.Collapsed;
			if (_items.Count == 0) { ShowError("أضف منتجاً واحداً على الأقل"); return; }

			BtnSave.IsEnabled = false;
			try
			{
				var subtotal = _items.Sum(i => i.TotalPrice);
				decimal.TryParse(TxtDiscount.Text, out decimal discountPct);
				discountPct = Math.Clamp(discountPct, 0, 100);
				var discountAmount = subtotal * discountPct / 100;

				var itemsToSave = _items.Select(i => new SalesItem
				{
					ProductId = i.ProductId,
					Quantity = i.Quantity,
					UnitPrice = i.UnitPrice
				}).ToList();

				var invoice = new SalesInvoice
				{
					Date = DateTime.Now,
					UserId = _session.CurrentUser!.Id,
					CustomerName = TxtCustomer.Text.Trim(),
					Notes = TxtNotes.Text.Trim(),
					DiscountPercent = discountPct,
					DiscountAmount = discountAmount,
					Subtotal = subtotal,
					Total = subtotal - discountAmount,
					Items = itemsToSave
				};

				var saved = await _salesService.CreateInvoiceAsync(invoice);

				// ── عرض نافذة الإيصال مع خيار الطباعة ──────────────
				// نحتاج نعمل reload للفاتورة بالـ items كاملة للعرض
				var receiptItems = _items.ToList(); // عندنا الـ Product navigation هنا
				var receiptDialog = new ReceiptPreviewDialog(saved!, receiptItems);
				receiptDialog.ShowDialog();

				BtnClear_Click(sender, e);
				await LoadProductsAsync();
			}
			catch (Exception ex)
			{
				ShowError($"حدث خطأ: {ex.Message}");
			}
			finally
			{
				BtnSave.IsEnabled = true;
			}
		}

		private void BtnClear_Click(object sender, RoutedEventArgs e)
		{
			_items.Clear();
			TxtCustomer.Text = "";
			TxtDiscount.Text = "0";
			TxtNotes.Text = "";
			CmbProducts.Text = "";
			CmbProducts.SelectedItem = null;
			CmbProducts.ItemsSource = _allProducts;
			TxtSelectedPrice.Text = "";
			_selectedProduct = null;
			TxtError.Visibility = Visibility.Collapsed;
		}

		private void ShowError(string msg)
		{
			TxtError.Text = msg;
			TxtError.Visibility = Visibility.Visible;
		}
	}
}
