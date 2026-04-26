using Core.Enums;
using Core.Interfaces.IService;
using Core.Models;
using System.Windows;

namespace StoreApp.UI.Views.Dialogs
{
    public partial class AddEditProductDialog : Window
    {
        private readonly IProductService _productService;
        private Product? _editingProduct;

        public AddEditProductDialog(IProductService productService)
        {
            InitializeComponent();
            _productService = productService;
        }

        // بنستخدمها لما نفتح الـ dialog — لو null معناها إضافة، لو فيها product معناها تعديل
        public void SetProduct(Product? product)
        {
            _editingProduct = product;

            if (product != null)
            {
                TxtTitle.Text          = "تعديل المنتج";
                TxtName.Text           = product.Name;
                TxtQuantity.Text       = product.Quantity.ToString();
                TxtSellPrice.Text      = product.SellPrice.ToString();
                TxtReorderLevel.Text   = product.ReorderLevel.ToString();
                CmbCategory.SelectedIndex = (int)product.Category;
            }
            else
            {
                TxtTitle.Text = "إضافة منتج جديد";
                CmbCategory.SelectedIndex = 0;
            }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;

            // Validation
            if (string.IsNullOrWhiteSpace(TxtName.Text))              { ShowError("اسم المنتج مطلوب"); return; }
            if (!int.TryParse(TxtQuantity.Text, out int qty))          { ShowError("الكمية يجب أن تكون رقم صحيح"); return; }
            if (!decimal.TryParse(TxtSellPrice.Text, out decimal price)) { ShowError("سعر البيع يجب أن يكون رقم"); return; }
            if (!int.TryParse(TxtReorderLevel.Text, out int reorder))  { ShowError("حد التنبيه يجب أن يكون رقم"); return; }

            BtnSave.IsEnabled = false;

            try
            {
                var category = (ProductCategory)CmbCategory.SelectedIndex;

                if (_editingProduct == null)
                {
                    // إضافة
                    var newProduct = new Product
                    {
                        Name         = TxtName.Text.Trim(),
                        Category     = category,
                        Quantity     = qty,
                        SellPrice    = price,
                        ReorderLevel = reorder,
                        IsActive     = true
                    };
                    await _productService.AddProductAsync(newProduct);
                }
                else
                {
                    // تعديل
                    _editingProduct.Name         = TxtName.Text.Trim();
                    _editingProduct.Category     = category;
                    _editingProduct.Quantity     = qty;
                    _editingProduct.SellPrice    = price;
                    _editingProduct.ReorderLevel = reorder;
                    await _productService.UpdateProductAsync(_editingProduct);
                }

                DialogResult = true;
                Close();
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

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowError(string msg)
        {
            TxtError.Text = msg;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
