using System.Net.Http.Json;
using ChitaiGorod.Data.Models;

namespace ChitaiGorod.Web.Services;

/// <summary>Клиент взаимодействия веб-приложения с ChitaiGorod.Api.</summary>
public class WebApiClient
{
    private readonly HttpClient _http;
    public WebApiClient(HttpClient http) => _http = http;

    public async Task<List<Product>> GetProductsAsync() =>
        await _http.GetFromJsonAsync<List<Product>>("api/products") ?? new();

    public async Task<Order?> CreateSingleItemOrderAsync(string article)
    {
        var req = new CreateOrderRequest(null, new List<OrderItemDto> { new(article, 1) });
        var resp = await _http.PostAsJsonAsync("api/orders", req);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<Order>() : null;
    }
}
