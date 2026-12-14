using ChitaiGorod.Data.Data;
using ChitaiGorod.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ChitaiGorod.Data.Services;

/// <summary>Сервис получения каталога товаров и издательств.</summary>
public class CatalogService
{
    private readonly ChitaiGorodContext _db;
    public CatalogService(ChitaiGorodContext db) => _db = db;

    public Task<List<Product>> GetProductsAsync() =>
        _db.Products.Include(p => p.Publisher).Include(p => p.Category).AsNoTracking().ToListAsync();

    public Task<List<Publisher>> GetPublishersAsync() =>
        _db.Publishers.AsNoTracking().OrderBy(p => p.Title).ToListAsync();
}

/// <summary>Сервис аутентификации пользователей.</summary>
public class AuthService
{
    private readonly ChitaiGorodContext _db;
    public AuthService(ChitaiGorodContext db) => _db = db;

    public Task<User?> LoginAsync(string login, string password) =>
        _db.Users.Include(u => u.Role).AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == login && u.Password == password);
}

/// <summary>Сервис оформления и редактирования заказов.</summary>
public class OrderService
{
    private readonly ChitaiGorodContext _db;
    public OrderService(ChitaiGorodContext db) => _db = db;

    public Task<List<Order>> GetOrdersAsync() =>
        _db.Orders.Include(o => o.User).Include(o => o.Status)
            .Include(o => o.OrderProducts).ThenInclude(op => op.Product)
            .OrderByDescending(o => o.Id).AsNoTracking().ToListAsync();

    public Task<List<Status>> GetStatusesAsync() => _db.Statuses.AsNoTracking().ToListAsync();

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("В заказе отсутствуют товары.");

        int nextId = (await _db.Orders.AnyAsync() ? await _db.Orders.MaxAsync(o => o.Id) : 0) + 1;
        var statusNew = await _db.Statuses.FirstAsync(s => s.Title == "Новый");

        var order = new Order
        {
            Id = nextId,
            OrderDate = DateTime.Now,
            DeliveryDate = DateTime.Now.AddDays(3),
            UserId = request.UserId,
            Code = Random.Shared.Next(100, 1000),
            StatusId = statusNew.Id
        };

        foreach (var item in request.Items)
        {
            var prod = await _db.Products.FirstOrDefaultAsync(p => p.Article == item.ProductArticle)
                ?? throw new InvalidOperationException($"Товар {item.ProductArticle} не найден.");
            if (prod.Quantity < item.Count)
                throw new InvalidOperationException($"Недостаточно экземпляров «{prod.Title}» (в наличии: {prod.Quantity}).");

            prod.Quantity -= item.Count;
            order.OrderProducts.Add(new OrderProduct
            {
                OrderId = order.Id,
                ProductArticle = item.ProductArticle,
                Count = item.Count
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return await _db.Orders.Include(o => o.User).Include(o => o.Status)
            .Include(o => o.OrderProducts).ThenInclude(op => op.Product)
            .FirstAsync(o => o.Id == order.Id);
    }

    public async Task<bool> UpdateOrderAsync(int id, UpdateOrderRequest req)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return false;
        order.StatusId = req.StatusId;
        order.DeliveryDate = req.DeliveryDate;
        await _db.SaveChangesAsync();
        return true;
    }
}
