using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using ChitaiGorod.Data.Models;
using ChitaiGorod.Wpf.Services;

namespace ChitaiGorod.Wpf.Views;

/// <summary>Окно просмотра и редактирования заказов для менеджера и администратора.</summary>
public partial class ManageOrdersWindow : Window
{
    private List<Order> _orders = new();

    public ManageOrdersWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadOrdersAsync();
    }

    private async Task LoadOrdersAsync()
    {
        try
        {
            var statuses = await AppState.Api.GetFromJsonAsync<List<Status>>("api/orders/statuses") ?? new();
            StatusCombo.ItemsSource = statuses;
            _orders = await AppState.Api.GetFromJsonAsync<List<Order>>("api/orders") ?? new();
            OrdersGrid.ItemsSource = _orders;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is Order order)
        {
            SelectedOrderLabel.Text = $"Заказ №{order.Id}:";
            StatusCombo.SelectedValue = order.StatusId;
            DeliveryPicker.SelectedDate = order.DeliveryDate;
        }
    }

    private async void SaveOrderBtn_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not Order order || StatusCombo.SelectedValue is not int statusId)
            return;

        var req = new UpdateOrderRequest(statusId, DeliveryPicker.SelectedDate);
        var resp = await AppState.Api.PutAsJsonAsync($"api/orders/{order.Id}", req);
        if (resp.IsSuccessStatusCode)
        {
            MessageBox.Show($"Заказ №{order.Id} обновлён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            await LoadOrdersAsync();
        }
        else
        {
            MessageBox.Show("Не удалось обновить заказ.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e) => Close();
}
