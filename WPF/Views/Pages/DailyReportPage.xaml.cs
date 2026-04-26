using Core.Interfaces.IService;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace StoreApp.UI.Views.Pages
{
    public partial class DailyReportPage : Page
    {
		private readonly IdailyReportService _reportService;
		private DailyReportResult? _currentReport;

		public DailyReportPage(IdailyReportService reportService)
		{
			InitializeComponent();
			_reportService = reportService;
			Loaded += async (_, _) => await LoadAsync(DateTime.Today);
		}

		private async void BtnLoad_Click(object sender, RoutedEventArgs e)
		{
			var date = DpReport.SelectedDate ?? DateTime.Today;
			await LoadAsync(date);
		}

		private async Task LoadAsync(DateTime date)
		{
			_currentReport = await _reportService.GetDailyReportAsync(date);

			TxtSalesCount.Text = _currentReport.SalesCount.ToString();
			TxtSalesTotal.Text = $"{_currentReport.SalesTotal:N2} ج";
			TxtPurchasesTotal.Text = $"{_currentReport.PurchasesTotal:N2} ج";
			TxtNetProfit.Text = $"{_currentReport.NetProfit:N2} ج";

			TxtNetProfit.Foreground = _currentReport.NetProfit >= 0
				? (Brush)FindResource("SuccessBrush")
				: (Brush)FindResource("DangerBrush");

			GridSales.ItemsSource = _currentReport.SalesInvoices;
			GridPurchases.ItemsSource = _currentReport.PurchaseInvoices;

			BtnPrint.IsEnabled = true;
		}

		private void BtnPrintReport_Click(object sender, RoutedEventArgs e)
		{
			if (_currentReport == null) return;

			var pd = new PrintDialog();
			if (pd.ShowDialog() != true) return;

			var doc = new FixedDocument();
			var page = new FixedPage
			{
				Width = pd.PrintableAreaWidth,
				Height = pd.PrintableAreaHeight
			};

			var panel = new StackPanel
			{
				Width = pd.PrintableAreaWidth - 60,
				Margin = new Thickness(30),
				FlowDirection = FlowDirection.RightToLeft
			};

			var date = DpReport.SelectedDate ?? DateTime.Today;

			void AddText(string text, double size = 13, bool bold = false, bool center = false,
						 string? color = null)
			{
				panel.Children.Add(new TextBlock
				{
					Text = text,
					FontSize = size,
					FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
					HorizontalAlignment = center ? HorizontalAlignment.Center : HorizontalAlignment.Stretch,
					TextWrapping = TextWrapping.Wrap,
					Margin = new Thickness(0, 3, 0, 3),
					FontFamily = new FontFamily("Arial"),
					Foreground = color != null
						? new SolidColorBrush((Color)ColorConverter.ConvertFromString(color))
						: Brushes.Black
				});
			}

			void AddLine() => panel.Children.Add(new Border
			{
				Height = 1,
				Background = Brushes.LightGray,
				Margin = new Thickness(0, 8, 0, 8)
			});

			void AddRow(string label, string value, bool bold = false)
			{
				var g = new Grid { Margin = new Thickness(0, 3, 0, 3) };
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
				var lbl = new TextBlock { Text = label, FontSize = 13, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal, FontFamily = new FontFamily("Arial"), HorizontalAlignment = HorizontalAlignment.Right };
				var val = new TextBlock { Text = value, FontSize = 13, FontWeight = bold ? FontWeights.Bold : FontWeights.Normal, FontFamily = new FontFamily("Arial"), HorizontalAlignment = HorizontalAlignment.Left };
				Grid.SetColumn(lbl, 0); Grid.SetColumn(val, 1);
				g.Children.Add(lbl); g.Children.Add(val);
				panel.Children.Add(g);
			}

			// ── Header ──
			AddText("نظام إدارة المحل", 18, bold: true, center: true);
			AddText("موبايلات وإكسسوارات", 12, center: true, color: "#718096");
			AddText($"التقرير اليومي  —  {date:yyyy/MM/dd}", 14, bold: true, center: true);
			AddLine();

			// ── Summary ──
			AddText("ملخص اليوم", 14, bold: true);
			AddRow("عدد فواتير البيع:", _currentReport.SalesCount.ToString());
			AddRow("إجمالي المبيعات:", $"{_currentReport.SalesTotal:N2} ج");
			AddRow("إجمالي المشتريات:", $"{_currentReport.PurchasesTotal:N2} ج");
			AddRow("صافي الربح:", $"{_currentReport.NetProfit:N2} ج", bold: true);
			AddLine();

			// ── Sales ──
			if (_currentReport.SalesInvoices.Any())
			{
				AddText("فواتير البيع", 13, bold: true);
				foreach (var inv in _currentReport.SalesInvoices)
					AddRow($"{inv.InvoiceNumber}  |  {inv.CustomerName}  |  {inv.Date:HH:mm}",
						   $"{inv.Total:N2} ج");
				AddLine();
			}

			// ── Purchases ──
			if (_currentReport.PurchaseInvoices.Any())
			{
				AddText("فواتير الشراء", 13, bold: true);
				foreach (var inv in _currentReport.PurchaseInvoices)
					AddRow($"{inv.InvoiceNumber}  |  {inv.SupplierName}  |  {inv.Date:HH:mm}",
						   $"{inv.TotalCost:N2} ج");
			}

			FixedPage.SetLeft(panel, 0);
			FixedPage.SetTop(panel, 0);
			page.Children.Add(panel);

			var pageContent = new PageContent();
			((System.Windows.Markup.IAddChild)pageContent).AddChild(page);
			doc.Pages.Add(pageContent);

			pd.PrintDocument(doc.DocumentPaginator, $"تقرير {date:yyyy-MM-dd}");
			MessageBox.Show("✅ تم إرسال التقرير للطباعة",
				"طباعة", MessageBoxButton.OK, MessageBoxImage.Information);
		}
	}
}
