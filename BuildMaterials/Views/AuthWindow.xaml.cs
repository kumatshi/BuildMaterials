using System.Windows;
using BuildMaterials.Helpers;
using BuildMaterials.Services;

namespace BuildMaterials.Views;

public partial class AuthWindow : Window
{
    public AuthWindow()
    {
        InitializeComponent();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private async void OnLoginClick(object sender, RoutedEventArgs e)
    {
        ErrorMessage.Visibility = Visibility.Collapsed;
        var login = LoginInput.Text.Trim();
        var password = PasswordInput.Password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            ShowError("Введите логин и пароль.");
            return;
        }

        try
        {
            var user = await AuthValidator.ValidateCredentialsAsync(login, password);
            if (user == null)
            {
                ShowError("Неверный логин или пароль.");
                return;
            }

            SessionManager.ActiveUser = user;
            var main = new MainWindow(false);
            main.Show();
            Close();
        }
        catch (Exception ex)
        {
            ShowError($"Ошибка: {ex.Message}");
        }
    }

    private void OnGuestClick(object sender, RoutedEventArgs e)
    {
        SessionManager.ActiveUser = null;
        var main = new MainWindow(true);
        main.Show();
        Close();
    }

    private void ShowError(string message)
    {
        ErrorMessage.Text = message;
        ErrorMessage.Visibility = Visibility.Visible;
    }
}