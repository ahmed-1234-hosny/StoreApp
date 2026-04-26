using Microsoft.Extensions.DependencyInjection;
using StoreApp.UI.Helpers;
using StoreApp.UI.Views.Pages;
using System.Windows;

namespace StoreApp.UI.Views
{
    public partial class MainWindow : Window
    {
        private readonly NavigationService _nav;
        private readonly SessionService _session;

        public MainWindow(NavigationService nav, SessionService session)
        {
            InitializeComponent();
            _nav = nav;
            _session = session;

            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // سجّل الـ Frame في NavigationService
            _nav.SetFrame(MainFrame);

            // اعرض اسم المستخدم
            TxtCurrentUser.Text = $"{_session.CurrentUser?.Username}  ({(_session.IsAdmin ? "مدير" : "مساعد")})";

            // لو Admin بس اظهر فاتورة شراء
            BtnNavPurchase.Visibility = _session.IsAdmin
                ? Visibility.Visible
                : Visibility.Collapsed;

            // افتح Dashboard مباشرة
            _nav.NavigateTo(App.Services.GetRequiredService<DashboardPage>());
        }

        private void NavDashboard_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<DashboardPage>());

        private void NavProducts_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<ProductsPage>());

        private void NavSales_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<SalesInvoicePage>());

        private void NavPurchase_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<PurchaseInvoicePage>());

        private void NavInvoices_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<InvoicesListPage>());

        private void NavReport_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<DailyReportPage>());

        private void NavLowStock_Click(object sender, RoutedEventArgs e) =>
            _nav.NavigateTo(App.Services.GetRequiredService<LowStockPage>());

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            _session.Logout();
            var login = App.Services.GetRequiredService<LoginWindow>();
            login.Show();
            Close();
        }
    }
}
