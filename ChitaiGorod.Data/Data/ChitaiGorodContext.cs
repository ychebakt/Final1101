using ChitaiGorod.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ChitaiGorod.Data.Data;

/// <summary>Контекст данных Entity Framework Core для базы ChitaiGorodDB.</summary>
public class ChitaiGorodContext : DbContext
{
    public ChitaiGorodContext(DbContextOptions<ChitaiGorodContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().ToTable("Role");
        modelBuilder.Entity<User>().ToTable("User");
        modelBuilder.Entity<Category>().ToTable("Category");
        modelBuilder.Entity<Publisher>().ToTable("Publisher");
        modelBuilder.Entity<Product>().ToTable("Product");
        modelBuilder.Entity<Status>().ToTable("Status");
        modelBuilder.Entity<Order>().ToTable("Order");
        modelBuilder.Entity<OrderProduct>(e =>
        {
            e.ToTable("OrderProduct");
            e.HasKey(x => new { x.OrderId, x.ProductArticle });
        });
    }
}
