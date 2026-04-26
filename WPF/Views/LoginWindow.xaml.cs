using Data.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.UI.Helpers;
using System.Windows;
using System.Windows.Input;

namespace StoreApp.UI.Views
{
    public partial class LoginWindow : Window
    {
        private readonly StoreDBContext _db;
        private readonly SessionService _session;

        public LoginWindow(StoreDBContext db, SessionService session)
        {
            InitializeComponent();
            _db = db;
            _session = session;
            Loaded += (_, _) => TxtUsername.Focus();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                BtnLogin_Click(sender, e);
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;

            var username = TxtUsername.Text.Trim();
            var password = PbPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("من فضلك ادخل اسم المستخدم وكلمة المرور");
                return;
            }

            BtnLogin.IsEnabled = false;
            BtnLogin.Content = "جاري التحقق...";

            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

                if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    ShowError("اسم المستخدم أو كلمة المرور غير صحيحة");
                    return;
                }

                _session.Login(user);

                var mainWindow = App.Services.GetRequiredService<MainWindow>();

				mainWindow.WindowState = WindowState.Maximized;
				mainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;

				Application.Current.MainWindow = mainWindow;

				mainWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"حدث خطأ: {ex.Message}");
            }
            finally
            {
                BtnLogin.IsEnabled = true;
                BtnLogin.Content = "تسجيل الدخول";
            }
        }

        private void ShowError(string msg)
        {
            TxtError.Text = msg;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
