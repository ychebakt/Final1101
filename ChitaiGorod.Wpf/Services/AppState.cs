using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Media.Imaging;
using ChitaiGorod.Data.Models;

namespace ChitaiGorod.Wpf.Services;

/// <summary>Элемент текущего формируемого заказа в терминале.</summary>
public class CartItem
{
    public Product Product { get; set; } = null!;
    public int Count { get; set; }
    public decimal Subtotal => Product.FinalPrice * Count;
}

/// <summary>Глобальное состояние сессии и текущего заказа (п. 7 и 8 ТЗ).</summary>
public static class AppState
{
    public static HttpClient Api { get; } = new() { BaseAddress = new Uri("http://localhost:5050/") };
    public static User? CurrentUser { get; set; }
    public static List<CartItem> CurrentOrderItems { get; } = new();

    public static void AddToOrder(Product product)
    {
        var existing = CurrentOrderItems.FirstOrDefault(i => i.Product.Article == product.Article);
        if (existing != null)
            existing.Count++;
        else
            CurrentOrderItems.Add(new CartItem { Product = product, Count = 1 });
    }

    public static void ClearOrder() => CurrentOrderItems.Clear();

    public static BitmapImage? LoadProductImage(string? imageFileName)
    {
        string resDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
        string target = !string.IsNullOrWhiteSpace(imageFileName)
            ? Path.Combine(resDir, imageFileName)
            : Path.Combine(resDir, "picture.png");

        if (!File.Exists(target))
            target = Path.Combine(resDir, "picture.png");

        if (!File.Exists(target))
            return null;

        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.UriSource = new Uri(target, UriKind.Absolute);
        bmp.EndInit();
        return bmp;
    }
}

/// <summary>Модель отображения карточки товара в списке WPF.</summary>
public class ProductCardViewModel
{
    public Product Source { get; }
    public ProductCardViewModel(Product p) => Source = p;

    public string HeaderText => $"{Source.Title}, {Source.Author}";
    public string DescriptionText => string.IsNullOrWhiteSpace(Source.Description) ? "Описание отсутствует" : Source.Description;
    public string CategoryText => $"Категория: {Source.Category?.Title}";
    public string PublisherText => $"Производитель: {Source.Publisher?.Title}";
    public string PriceText => Source.HasDiscount
        ? $"{Source.FinalPrice:0.00} ₽ (скидка {Source.Discount}%, было {Source.Price:0.00} ₽)"
        : $"{Source.Price:0.00} ₽";
    public BitmapImage? Photo => AppState.LoadProductImage(Source.Image);
}
