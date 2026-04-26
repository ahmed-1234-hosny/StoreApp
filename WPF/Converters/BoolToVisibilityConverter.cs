using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StoreApp.UI.Converters
{
    // بيستخدم في الـ XAML لما نعايز نخبي حاجة بناءً على true/false
    // مثال: Visibility="{Binding IsAdmin, Converter={StaticResource BoolToVis}}"
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = value is bool b && b;
            // لو في parameter "Inverse" يعكس النتيجة
            if (parameter?.ToString() == "Inverse")
                flag = !flag;
            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
