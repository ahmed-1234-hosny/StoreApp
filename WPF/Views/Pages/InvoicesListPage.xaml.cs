using Core.Interfaces.IService;
using Core.Models;
using StoreApp.UI.Views.Dialogs;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StoreApp.UI.Views.Pages
{
    public partial class InvoicesListPage : Page
    {
		private readonly ISalesInvoiceService _salesService;
		private readonly IPurchaseInvoicService _purchaseService;

		public InvoicesListPage(ISalesInvoiceService salesService,
								IPurchaseInvoicService purchaseService)
		{
			InitializeComponent();
			_salesService = salesService;
			_purchaseService = purchaseService;
			Loaded += async (_, _) => await SearchAsync();
		}

		private async void BtnSearch_Click(object sender, RoutedEventArgs e) => await SearchAsync();

		private async Task SearchAsync()
		{
			var from = DpFrom.SelectedDate ?? DateTime.Today;
			var to = DpTo.SelectedDate ?? DateTime.Today;

			var sales = (await _salesService.GetAllAsync())
				.Where(s => s.Date.Date >= from.Date && s.Date.Date <= to.Date)
				.OrderByDescending(s => s.Date).ToList();

			var purchases = (await _purchaseService.GetAllAsync())
				.Where(p => p.Date.Date >= from.Date && p.Date.Date <= to.Date)
				.OrderByDescending(p => p.Date).ToList();

			GridSales.ItemsSource = sales;
			GridPurchases.ItemsSource = purchases;
		}

		// دبل كليك على الصف
		private async void GridSales_DoubleClick(object sender, MouseButtonEventArgs e)
		{
			if (GridSales.SelectedItem is SalesInvoice invoice)
				await OpenReceiptAsync(invoice);
		}

		// زرار الطباعة في كل سطر
		private async void BtnPrintSales_Click(object sender, RoutedEventArgs e)
		{
			if ((sender as Button)?.Tag is SalesInvoice invoice)
				await OpenReceiptAsync(invoice);
		}

		private async Task OpenReceiptAsync(SalesInvoice invoice)
		{
			// جيب الفاتورة بالـ Items كاملة من الـ DB
			var full = await _salesService.GetByIdAsync(invoice.Id);
			if (full?.Items == null) return;

			var items = full.Items.ToList();
			var dialog = new ReceiptPreviewDialog(full, items);
			dialog.ShowDialog();
		}
	}
}
