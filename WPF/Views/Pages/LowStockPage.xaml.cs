using Core.Interfaces.IService;
using System.Windows.Controls;

namespace StoreApp.UI.Views.Pages
{
    public partial class LowStockPage : Page
    {
        private readonly IProductService _productService;

        public LowStockPage(IProductService productService)
        {
            InitializeComponent();
            _productService = productService;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var products = (await _productService.GetLowStockProductsAsync()).ToList();
            GridLowStock.ItemsSource = products;

            var outOfStock  = products.Count(p => p.Quantity == 0);
            var lowButAvail = products.Count(p => p.Quantity > 0);

            TxtInfo.Text = $"إجمالي المنتجات تحت حد التنبيه: {products.Count}  |  " +
                           $"نفد المخزون تماماً: {outOfStock}  |  " +
                           $"كمية منخفضة: {lowButAvail}";
        }
    }
}
