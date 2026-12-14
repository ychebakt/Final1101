using ChitaiGorod.Data.Models;
using ChitaiGorod.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ChitaiGorod.Web.Pages;

/// <summary>Модель страницы каталога книг терминального веб-приложения.</summary>
public class IndexModel : PageModel
{
    private readonly WebApiClient _api;
    public IndexModel(WebApiClient api) => _api = api;

    public List<Product> Products { get; set; } = new();

    public async Task OnGetAsync()
    {
        Products = await _api.GetProductsAsync();
    }

    public async Task<IActionResult> OnPostOrderAsync(string article, string title, decimal finalPrice)
    {
        var order = await _api.CreateSingleItemOrderAsync(article);
        return RedirectToPage("/OrderAdded", new
        {
            title,
            price = finalPrice.ToString("0.00"),
            orderId = order?.Id ?? 0,
            code = order?.Code ?? 0
        });
    }
}
