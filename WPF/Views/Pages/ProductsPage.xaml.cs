using Core.Interfaces.IService;
using Core.Models;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.UI.Views.Dialogs;
using System.Windows;
using System.Windows.Controls;

namespace StoreApp.UI.Views.Pages
{
    public partial class ProductsPage : Page
    {
        private readonly IProductService _productService;
        private List<Product> _allProducts = [];

        public ProductsPage(IProductService productService)
        {
            InitializeComponent();
            _productService = productService;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            _allProducts = (await _productService.GetAllProductsAsync()).ToList();
            GridProducts.ItemsSource = _allProducts;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = TxtSearch.Text.Trim().ToLower();
            GridProducts.ItemsSource = string.IsNullOrEmpty(q)
                ? _allProducts
                : _allProducts.Where(p => p.Name.ToLower().Contains(q)).ToList();
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e) => await LoadAsync();

        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = App.Services.GetRequiredService<AddEditProductDialog>();
            dialog.SetProduct(null);
            if (dialog.ShowDialog() == true)
                await LoadAsync();
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not Product product) return;
            var dialog = App.Services.GetRequiredService<AddEditProductDialog>();
            dialog.SetProduct(product);
            if (dialog.ShowDialog() == true)
                await LoadAsync();
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is not Product product) return;

            var result = MessageBox.Show(
                $"هل تريد حذف المنتج '{product.Name}'؟\n(سيتم إخفاؤه فقط وليس الحذف الفعلي)",
                "تأكيد الحذف", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                await _productService.DeleteProductAsync(product.Id);
                await LoadAsync();
            }
        }
    }
}
