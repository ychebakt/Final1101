using System.IO;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ChitaiGorod.Data.Models;
using ChitaiGorod.Wpf.Services;
using Microsoft.Win32;

namespace ChitaiGorod.Wpf.Views;

/// <summary>Окно просмотра и оформления заказа с сохранением талона в .txt.</summary>
public partial class OrderWindow : Window
{
    public OrderWindow()
    {
        InitializeComponent();
        ClientInfoText.Text = AppState.CurrentUser != null
            ? $"Клиент: {AppState.CurrentUser.FullName}"
            : "Клиент: Неавторизованный гость";
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        AppState.CurrentOrderItems.RemoveAll(i => i.Count <= 0);
        ItemsGrid.ItemsSource = null;
        ItemsGrid.ItemsSource = AppState.CurrentOrderItems;
        decimal total = AppState.CurrentOrderItems.Sum(i => i.Subtotal);
        TotalSumText.Text = $"Итого: {total:0.00} ₽";
        SubmitOrderBtn.IsEnabled = AppState.CurrentOrderItems.Count > 0;
    }

    private void ItemsGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        Dispatcher.BeginInvoke(RefreshGrid);
    }

    private void RemoveRowBtn_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: CartItem item })
        {
            AppState.CurrentOrderItems.Remove(item);
            RefreshGrid();
        }
    }

    private async void SubmitOrderBtn_Click(object sender, RoutedEventArgs e)
    {
        if (AppState.CurrentOrderItems.Count == 0) return;

        var req = new CreateOrderRequest(
            AppState.CurrentUser?.Id,
            AppState.CurrentOrderItems.Select(i => new OrderItemDto(i.Product.Article, i.Count)).ToList()
        );

        try
        {
            var resp = await AppState.Api.PostAsJsonAsync("api/orders", req);
            if (!resp.IsSuccessStatusCode)
            {
                string err = await resp.Content.ReadAsStringAsync();
                MessageBox.Show(err, "Ошибка оформления заказа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var created = await resp.Content.ReadFromJsonAsync<Order>();
            if (created != null)
            {
                decimal totalSum = AppState.CurrentOrderItems.Sum(i => i.Subtotal);
                SaveReceiptToTxt(created, AppState.CurrentOrderItems, totalSum);
                AppState.ClearOrder();
                MessageBox.Show($"Заказ №{created.Id} оформлен! Код получения: {created.Code}",
                    "Заказ создан", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сети: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static void SaveReceiptToTxt(Order order, List<CartItem> items, decimal totalSum)
    {
        var dlg = new SaveFileDialog
        {
            Filter = "Текстовый файл (*.txt)|*.txt",
            FileName = $"Талон_заказа_{order.Id}.txt",
            Title = "Сохранение талона на получение заказа"
        };

        if (dlg.ShowDialog() == true)
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== ТАЛОН НА ПОЛУЧЕНИЕ ЗАКАЗА (ЧИТАЙ-ГОРОД) ===");
            sb.AppendLine($"Номер заказа: {order.Id}");
            sb.AppendLine($"Дата заказа: {order.OrderDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Код получения: {order.Code}");
            sb.AppendLine("-----------------------------------------------");
            sb.AppendLine("Состав заказа:");
            foreach (var item in items)
                sb.AppendLine($"- {item.Product.Title} ({item.Product.Article}) x {item.Count} шт. = {item.Subtotal:0.00} ₽");
            sb.AppendLine("-----------------------------------------------");
            sb.AppendLine($"Итоговая сумма: {totalSum:0.00} ₽");
            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
        }
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e) => Close();
}
