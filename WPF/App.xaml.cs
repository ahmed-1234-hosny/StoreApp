using Core.Interfaces.IRepo;
using Core.Interfaces.IService;
using Core.Services;
using System.Data;
using System;
//using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.UI.Helpers;
using StoreApp.UI.Views;
using StoreApp.UI.Views.Dialogs;
using StoreApp.UI.Views.Pages;
using System.Windows;
using Data.Data;
using Microsoft.EntityFrameworkCore;
using Data.Repo;

namespace StoreApp.UI
{
    public partial class App : Application
    {
		public static IServiceProvider Services { get; private set; } = null!;

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			// catch أي exception مش متاخدة عشان نعرض الـ error بدل ما التطبيق يقفل بصمت
			DispatcherUnhandledException += (_, ex) =>
			{
				var msg = $"Message: {ex.Exception.Message}\n\n" +
						  $"Inner: {ex.Exception.InnerException?.Message}\n\n" +
						  $"Source: {ex.Exception.Source}\n\n" +
						  $"StackTrace:\n{ex.Exception.StackTrace}";

				MessageBox.Show(msg, "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
				ex.Handled = true;
			};

			var services = new ServiceCollection();

			// ── Database ──────────────────────────────────────────
			services.AddDbContext<StoreDBContext>(options =>
				options.UseSqlite("Data Source=store.db"),
				ServiceLifetime.Transient);

			// ── Repositories ──────────────────────────────────────
			services.AddTransient<IProductRepo, ProductRepo>();
			services.AddTransient<ISalesInvoiceRepo, SalesInvoiceRepo>();
			services.AddTransient<IPurchaseInvoiceRepo, PurchaseInvoiceRepo>();

			// ── Services ──────────────────────────────────────────
			services.AddTransient<IProductService, ProductService>();
			services.AddTransient<ISalesInvoiceService, SalesInvoiceService>();
			services.AddTransient<IPurchaseInvoicService, PurchaseInvoiceService>();
			services.AddTransient<IdailyReportService, DailyReportService>();

			// ── Helpers (Singleton) ───────────────────────────────
			services.AddSingleton<SessionService>();
			services.AddSingleton<NavigationService>();

			// ── Windows ───────────────────────────────────────────
			services.AddTransient<LoginWindow>();
			services.AddTransient<MainWindow>();

			// ── Pages ─────────────────────────────────────────────
			services.AddTransient<DashboardPage>();
			services.AddTransient<ProductsPage>();
			services.AddTransient<SalesInvoicePage>();
			services.AddTransient<PurchaseInvoicePage>();
			services.AddTransient<InvoicesListPage>();
			services.AddTransient<DailyReportPage>();
			services.AddTransient<LowStockPage>();

			// ── Dialogs ───────────────────────────────────────────
			services.AddTransient<AddEditProductDialog>();

			Services = services.BuildServiceProvider();

			// ── تأكد من الـ DB ────────────────────────────────────
			using var scope = Services.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<StoreDBContext>();
			db.Database.Migrate();

			// ── افتح Login ────────────────────────────────────────
			var loginWindow = Services.GetRequiredService<LoginWindow>();
			loginWindow.Show();
		}
	}
}
