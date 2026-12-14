using ChitaiGorod.Data.Models;
using ChitaiGorod.Data.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChitaiGorod.Api.Controllers;

/// <summary>API каталога книг.</summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly CatalogService _service;
    public ProductsController(CatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll() => Ok(await _service.GetProductsAsync());

    [HttpGet("publishers")]
    public async Task<ActionResult<List<Publisher>>> GetPublishers() => Ok(await _service.GetPublishersAsync());
}

/// <summary>API авторизации.</summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;
    public AuthController(AuthService service) => _service = service;

    [HttpPost("login")]
    public async Task<ActionResult<User>> Login([FromBody] LoginRequest req)
    {
        var user = await _service.LoginAsync(req.Login, req.Password);
        return user is null ? Unauthorized("Неверный логин или пароль.") : Ok(user);
    }
}

/// <summary>API заказов.</summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _service;
    public OrdersController(OrderService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll() => Ok(await _service.GetOrdersAsync());

    [HttpGet("statuses")]
    public async Task<ActionResult<List<Status>>> GetStatuses() => Ok(await _service.GetStatusesAsync());

    [HttpPost]
    public async Task<ActionResult<Order>> Create([FromBody] CreateOrderRequest req)
    {
        try { return Ok(await _service.CreateOrderAsync(req)); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderRequest req) =>
        await _service.UpdateOrderAsync(id, req) ? NoContent() : NotFound();
}
