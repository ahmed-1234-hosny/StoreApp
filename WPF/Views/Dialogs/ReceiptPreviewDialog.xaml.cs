using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StoreApp.UI.Views.Dialogs
{
	/// <summary>
	/// Interaction logic for ReceiptPreviewDialog.xaml
	/// </summary>
	public partial class ReceiptPreviewDialog : Window
	{
		private readonly SalesInvoice _invoice;
		private readonly List<SalesItem> _items;

		public ReceiptPreviewDialog(SalesInvoice invoice, List<SalesItem> items)
		{
			InitializeComponent();
			_invoice = invoice;
			_items = items;

			Loaded += (_, _) => PopulateReceipt();
		}

		private void PopulateReceipt()
		{
			TxtInvoiceNumber.Text = _invoice.InvoiceNumber ?? "---";
			TxtDate.Text = _invoice.Date.ToString("yyyy/MM/dd  hh:mm tt");
			TxtCustomer.Text = string.IsNullOrEmpty(_invoice.CustomerName) ? "عميل نقدي" : _invoice.CustomerName;
			TxtSubtotal.Text = $"{_invoice.Subtotal:N2} ج";
			TxtTotal.Text = $"{_invoice.Total:N2} ج";

			// خصم
			if (_invoice.DiscountAmount > 0)
			{
				TxtDiscount.Text = $"- {_invoice.DiscountAmount:N2} ج ({_invoice.DiscountPercent:N0}%)";
				DiscountRow.Visibility = Visibility.Visible;
			}

			// ملاحظات
			if (!string.IsNullOrEmpty(_invoice.Notes))
			{
				TxtNotes.Text = $"ملاحظة: {_invoice.Notes}";
				TxtNotes.Visibility = Visibility.Visible;
			}

			ItemsList.ItemsSource = _items;
		}

		private void BtnPrint_Click(object sender, RoutedEventArgs e)
		{
			var pd = new PrintDialog();

			// لو المستخدم اختار طابعة وضغط OK
			if (pd.ShowDialog() == true)
			{
				// بنبني الـ visual اللي هيتطبع
				var doc = BuildPrintDocument(pd);
				pd.PrintDocument(doc.DocumentPaginator, $"فاتورة {_invoice.InvoiceNumber}");

				MessageBox.Show("✅ تم إرسال الفاتورة للطباعة",
					"طباعة", MessageBoxButton.OK, MessageBoxImage.Information);
				Close();
			}
		}

		private FixedDocument BuildPrintDocument(PrintDialog pd)
		{
			var doc = new FixedDocument();
			var page = new FixedPage
			{
				Width = pd.PrintableAreaWidth,
				Height = pd.PrintableAreaHeight
			};

			// بنعمل StackPanel بسيط للطباعة
			var panel = new StackPanel
			{
				Width = pd.PrintableAreaWidth - 40,
				Margin = new Thickness(20),
				FlowDirection = FlowDirection.RightToLeft
			};

			void AddText(string text, double size = 13, bool bold = false, bool center = false)
			{
				panel.Children.Add(new TextBlock
				{
					Text = text,
					FontSize = size,
					FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
					HorizontalAlignment = center ? HorizontalAlignment.Center : HorizontalAlignment.Stretch,
					TextWrapping = TextWrapping.Wrap,
					Margin = new Thickness(0, 2, 0, 2),
					FontFamily = new FontFamily("Arial")
				});
			}

			void AddLine() => panel.Children.Add(new Border
			{
				Height = 1,
				Background = Brushes.Gray,
				Margin = new Thickness(0, 6, 0, 6)
			});

			AddText("نظام إدارة المحل", 16, bold: true, center: true);
			AddText("موبايلات وإكسسوارات", 12, center: true);
			AddLine();
			AddText($"رقم الفاتورة: {_invoice.InvoiceNumber}", 13, bold: true);
			AddText($"التاريخ: {_invoice.Date:yyyy/MM/dd  hh:mm tt}");
			AddText($"العميل: {(string.IsNullOrEmpty(_invoice.CustomerName) ? "عميل نقدي" : _invoice.CustomerName)}");
			AddLine();

			foreach (var item in _items)
			{
				AddText($"{item.Product?.Name ?? "---"}   x{item.Quantity}   =   {item.TotalPrice:N2} ج");
			}

			AddLine();
			AddText($"المجموع: {_invoice.Subtotal:N2} ج");
			if (_invoice.DiscountAmount > 0)
				AddText($"الخصم: - {_invoice.DiscountAmount:N2} ج");
			AddText($"الإجمالي: {_invoice.Total:N2} ج", 15, bold: true);

			if (!string.IsNullOrEmpty(_invoice.Notes))
			{
				AddLine();
				AddText($"ملاحظة: {_invoice.Notes}", 12);
			}

			AddLine();
			AddText("شكراً لزيارتكم 🙏", 12, center: true);

			FixedPage.SetLeft(panel, 0);
			FixedPage.SetTop(panel, 0);
			page.Children.Add(panel);

			var pageContent = new PageContent();
			((IAddChild)pageContent).AddChild(page);
			doc.Pages.Add(pageContent);

			return doc;
		}

		private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();
	}
}
