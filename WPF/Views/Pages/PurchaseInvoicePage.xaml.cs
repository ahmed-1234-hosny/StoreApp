using Core.Interfaces.IService;
using Core.Models;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.UI.Views.Dialogs;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace StoreApp.UI.Views.Pages
{
    public partial class PurchaseInvoicePage : Page
    {
		private readonly IProductService _productService;
		private readonly IPurchaseInvoicService _purchaseService;

		private List<Product> _products = [];
		private readonly ObservableCollection<PurchaseItem> _items = [];

		public PurchaseInvoicePage(IProductService productService,
								   IPurchaseInvoicService purchaseService)
		{
			InitializeComponent();
			_productService = productService;
			_purchaseService = purchaseService;

			GridItems.ItemsSource = _items;
			_items.CollectionChanged += (_, _) => UpdateTotal();

			Loaded += async (_, _) => await LoadProductsAsync();
		}

		private async Task LoadProductsAsync()
		{
			_products = (await _productService.GetAllProductsAsync())
						.Where(p => p.IsActive).ToList();
			CmbProducts.ItemsSource = _products;
		}

		private async void BtnNewProduct_Click(object sender, RoutedEventArgs e)
		{
			var dialog = App.Services.GetRequiredService<AddEditProductDialog>();
			dialog.SetProduct(null);

			if (dialog.ShowDialog() == true)
			{
				// تحديث القائمة وتحديد المنتج الجديد تلقائياً
				await LoadProductsAsync();
				CmbProducts.SelectedItem = _products.LastOrDefault();
			}
		}

		private void BtnAddItem_Click(object sender, RoutedEventArgs e)
		{
			if (CmbProducts.SelectedItem is not Product product) { ShowError("اختر منتج أولاً"); return; }
			if (!int.TryParse(TxtItemQty.Text, out int qty) || qty <= 0) { ShowError("الكمية غير صحيحة"); return; }
			if (!decimal.TryParse(TxtUnitCost.Text, out decimal cost) || cost < 0) { ShowError("سعر التكلفة غير صحيح"); return; }

			var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
			if (existing != null)
			{
				var idx = _items.IndexOf(existing);
				_items[idx] = new PurchaseItem
				{
					ProductId = product.Id,
					Product = product,  // للعرض بس
					Quantity = existing.Quantity + qty,
					UnitCost = cost
				};
			}
			else
			{
				_items.Add(new PurchaseItem
				{
					ProductId = product.Id,
					Product = product,  // للعرض بس
					Quantity = qty,
					UnitCost = cost
				});
			}

			TxtError.Visibility = Visibility.Collapsed;
			TxtItemQty.Text = "1";
		}

		private void BtnRemoveItem_Click(object sender, RoutedEventArgs e)
		{
			if ((sender as Button)?.Tag is PurchaseItem item)
				_items.Remove(item);
		}

		private void UpdateTotal()
		{
			TxtTotal.Text = $"{_items.Sum(i => i.TotalCost):N2} ج";
		}

		private async void BtnSave_Click(object sender, RoutedEventArgs e)
		{
			TxtError.Visibility = Visibility.Collapsed;
			if (_items.Count == 0) { ShowError("أضف منتجاً واحداً على الأقل"); return; }

			BtnSave.IsEnabled = false;
			try
			{
				var itemsToSave = _items.Select(i => new PurchaseItem
				{
					ProductId = i.ProductId,
					Quantity = i.Quantity,
					UnitCost = i.UnitCost
				}).ToList();

				var invoice = new PurchaseInvoice
				{
					Date = DateTime.Now,
					SupplierName = TxtSupplier.Text.Trim(),
					Notes = TxtNotes.Text.Trim(),
					TotalCost = _items.Sum(i => i.TotalCost),
					Items = itemsToSave
				};

				var saved = await _purchaseService.CreateInvoiceAsync(invoice);
				MessageBox.Show($"✅ تم حفظ فاتورة الشراء رقم {saved.InvoiceNumber}",
					"تم الحفظ", MessageBoxButton.OK, MessageBoxImage.Information);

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
			TxtSupplier.Text = "";
			TxtNotes.Text = "";
			TxtError.Visibility = Visibility.Collapsed;
			CmbProducts.SelectedIndex = -1;
		}

		private void ShowError(string msg)
		{
			TxtError.Text = msg;
			TxtError.Visibility = Visibility.Visible;
		}
	}
}
