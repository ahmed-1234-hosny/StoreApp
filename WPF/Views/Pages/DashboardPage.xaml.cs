using Core.Interfaces.IService;
using System.Windows.Controls;

namespace StoreApp.UI.Views.Pages
{
    public partial class DashboardPage : Page
    {
        private readonly IdailyReportService _reportService;
        private readonly IProductService _productService;

        public DashboardPage(IdailyReportService reportService, IProductService productService)
        {
            InitializeComponent();
            _reportService = reportService;
            _productService = productService;
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            var report = await _reportService.GetDailyReportAsync(DateTime.Today);
            var lowStock = await _productService.GetLowStockProductsAsync();

            TxtTodaySales.Text     = $"{report.SalesTotal:N2} ج";
            TxtTodayPurchases.Text = $"{report.PurchasesTotal:N2} ج";
            TxtTodayProfit.Text    = $"{report.NetProfit:N2} ج";
            TxtLowStock.Text       = $"{lowStock.Count()} منتج";

            GridRecentSales.ItemsSource = report.SalesInvoices;
        }
    }
}
