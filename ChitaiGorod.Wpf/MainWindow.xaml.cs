using System.IO;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using ChitaiGorod.Data.Models;
using ChitaiGorod.Wpf.Services;
using ChitaiGorod.Wpf.Views;

namespace ChitaiGorod.Wpf;

/// <summary>Главное окно просмотра каталога товаров терминала «Читай-город».</summary>
public partial class MainWindow : Window
{
    private List<Product> _allProducts = new();
    private bool _isLoaded;

    public MainWindow()
    {
        InitializeComponent();
        LoadBranding();
        Loaded += async (_, _) =>
        {
            await LoadDataAsync();
            _isLoaded = true;
            ApplyFiltersAndSort();
        };
    }

    private void LoadBranding()
    {
        string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png");
        if (File.Exists(logoPath))
            LogoImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(logoPath));
    }

    private async Task LoadDataAsync()
    {
        try
        {
            _allProducts = await AppState.Api.GetFromJsonAsync<List<Product>>("api/products") ?? new();
            var publishers = await AppState.Api.GetFromJsonAsync<List<Publisher>>("api/products/publishers") ?? new();

            var items = new List<string> { "Все производители" };
            items.AddRange(publishers.Select(p => p.Title));
            PublisherCombo.ItemsSource = items;
            PublisherCombo.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка подключения к серверу API: {ex.Message}", "Ошибка сети",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void FilterControl_Changed(object sender, EventArgs e)
    {
        if (_isLoaded)
            ApplyFiltersAndSort();
    }

    private void ApplyFiltersAndSort()
    {
        IEnumerable<Product> query = _allProducts;

        string search = SearchBox.Text.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

        if (PublisherCombo.SelectedItem is string pub && pub != "Все производители")
            query = query.Where(p => p.Publisher?.Title == pub);

        if (decimal.TryParse(MinPriceBox.Text.Trim(), out decimal minP))
            query = query.Where(p => p.FinalPrice >= minP);

        if (decimal.TryParse(MaxPriceBox.Text.Trim(), out decimal maxP))
            query = query.Where(p => p.FinalPrice <= maxP);

        query = SortCombo.SelectedIndex switch
        {
            1 => query.OrderBy(p => p.FinalPrice),
            2 => query.OrderByDescending(p => p.FinalPrice),
            3 => query.OrderBy(p => p.Title),
            4 => query.OrderByDescending(p => p.Title),
            _ => query
        };

        var result = query.Select(p => new ProductCardViewModel(p)).ToList();
        ProductsList.ItemsSource = result;
        CounterText.Text = $"{result.Count} из {_allProducts.Count}";
    }

    private void OrderItemBtn_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Product prod })
        {
            if (prod.Quantity <= 0)
            {
                MessageBox.Show("Данной книги нет в наличии на складе.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AppState.AddToOrder(prod);
            UpdateOrderButtonVisibility();
        }
    }

    private void UpdateOrderButtonVisibility()
    {
        ViewOrderBtn.Visibility = AppState.CurrentOrderItems.Count > 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void AuthBtn_Click(object sender, RoutedEventArgs e)
    {
        if (AppState.CurrentUser != null)
        {
            AppState.CurrentUser = null;
            UserNameText.Text = "Гость";
            AuthBtn.Content = "Войти";
            ManageOrdersBtn.Visibility = Visibility.Collapsed;
            return;
        }

        var loginWin = new LoginWindow { Owner = this };
        if (loginWin.ShowDialog() == true && AppState.CurrentUser != null)
        {
            UserNameText.Text = AppState.CurrentUser.FullName;
            AuthBtn.Content = "Выйти";
            string? role = AppState.CurrentUser.Role?.Title;
            ManageOrdersBtn.Visibility = (role is "Администратор" or "Менеджер")
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }

    private async void ViewOrderBtn_Click(object sender, RoutedEventArgs e)
    {
        var orderWin = new OrderWindow { Owner = this };
        orderWin.ShowDialog();
        UpdateOrderButtonVisibility();
        await LoadDataAsync();
        ApplyFiltersAndSort();
    }

    private void ManageOrdersBtn_Click(object sender, RoutedEventArgs e)
    {
        var manageWin = new ManageOrdersWindow { Owner = this };
        manageWin.ShowDialog();
    }
}
