using System.Net.Http.Json;
using System.Windows;
using ChitaiGorod.Data.Models;
using ChitaiGorod.Wpf.Services;

namespace ChitaiGorod.Wpf.Views;

/// <summary>Окно авторизации пользователя.</summary>
public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();

    private async void LoginBtn_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string pass = PassBox.Password.Trim();
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
        {
            MessageBox.Show("Введите логин и пароль.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var resp = await AppState.Api.PostAsJsonAsync("api/auth/login", new LoginRequest(login, pass));
            if (resp.IsSuccessStatusCode)
            {
                AppState.CurrentUser = await resp.Content.ReadFromJsonAsync<User>();
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка связи с сервером: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelBtn_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
