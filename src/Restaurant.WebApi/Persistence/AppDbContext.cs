using Microsoft.EntityFrameworkCore;
using Restaurant.WebApi.Persistence.Entities;

namespace Restaurant.WebApi.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<ProductEntity> Products { get; set; }
    
    public DbSet<TableEntity> Tables { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<OrderDetailEntity> OrderDetails { get; set; }
    
    public DbSet<UserEntity> Users { get; set; }
}