using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChitaiGorod.Data.Models;

/// <summary>Роль пользователя в системе.</summary>
public class Role
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public ICollection<User> Users { get; set; } = new List<User>();
}

/// <summary>Учётная запись пользователя или сотрудника.</summary>
public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Role? Role { get; set; }
}

/// <summary>Категория книжной продукции.</summary>
public class Category
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

/// <summary>Издательство (производитель) книг.</summary>
public class Publisher
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

/// <summary>Товар (книга) в каталоге магазина.</summary>
public class Product
{
    [Key]
    public string Article { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Unit { get; set; } = "шт.";
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    public string Author { get; set; } = string.Empty;
    public int PublisherId { get; set; }
    public int CategoryId { get; set; }
    public int Discount { get; set; }
    public int Quantity { get; set; }
    public string? Description { get; set; }
    public string? Image { get; set; }

    public Publisher? Publisher { get; set; }
    public Category? Category { get; set; }

    /// <summary>Цена с учётом действующей скидки.</summary>
    [NotMapped]
    public decimal FinalPrice => Math.Round(Price * (100 - Discount) / 100m, 2);

    /// <summary>Признак наличия активной скидки.</summary>
    [NotMapped]
    public bool HasDiscount => Discount > 0;
}

/// <summary>Статус выполнения заказа.</summary>
public class Status
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

/// <summary>Заказ покупателя.</summary>
public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public int? UserId { get; set; }
    public int Code { get; set; }
    public int StatusId { get; set; }

    public User? User { get; set; }
    public Status? Status { get; set; }
    public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}

/// <summary>Позиция товара в составе заказа.</summary>
public class OrderProduct
{
    public int OrderId { get; set; }
    public string ProductArticle { get; set; } = string.Empty;
    public int Count { get; set; }
    public Order? Order { get; set; }
    public Product? Product { get; set; }
}

/// <summary>Запрос на вход в систему.</summary>
public record LoginRequest(string Login, string Password);

/// <summary>Позиция создаваемого заказа.</summary>
public record OrderItemDto(string ProductArticle, int Count);

/// <summary>Запрос на создание заказа.</summary>
public record CreateOrderRequest(int? UserId, List<OrderItemDto> Items);

/// <summary>Запрос на обновление статуса и даты доставки заказа.</summary>
public record UpdateOrderRequest(int StatusId, DateTime? DeliveryDate);
