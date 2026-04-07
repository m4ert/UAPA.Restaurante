using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Users;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Mappers;
using Restaurant.WebApi.Persistence.Entities;

namespace Restaurant.WebApi.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Idempotency check
        if (await context.Products.AnyAsync()) return;

        var random = new Random();

        var seedUsers = new List<CreateUserRequestDto>()
        {
            new(
                "System Admin",
                "admin", 
                "password123", 
                UserRole.Administrator
            ),
            new(
                "John Waiter",
                "waiter", 
                "password123", 
                UserRole.Server
            ),
            new(
                "Jane Cashier",
                "cashier", 
                "password123", 
                UserRole.Cashier
            ),
        };
        // 1. Seed Users
        var users = seedUsers
            .Select(UserMapper.ToEntity)
            .ToList();
        context.Users.AddRange(users);
        await context.SaveChangesAsync();

        // 2. Seed Categories
        var categories = new List<CategoryEntity>
        {
            new() { Code = "ARR", Name = "Arroces" },
            new() { Code = "PFU", Name = "Platos Fuertes" },
            new() { Code = "BEB", Name = "Bebidas" },
            new() { Code = "POS", Name = "Postres" }
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // 3. Seed Products
        var products = new List<ProductEntity>
        {
            new() { Code = "ARR-01", Name = "Arroz Blanco", Price = 50.00m, Stock = 100, CategoryId = categories[0].Id },
            new() { Code = "PFU-01", Name = "Pollo Guisado", Price = 150.00m, Stock = 50, CategoryId = categories[1].Id },
            new() { Code = "PFU-02", Name = "Mofongo", Price = 350.00m, Stock = 30, CategoryId = categories[1].Id },
            new() { Code = "BEB-01", Name = "Coca Cola", Price = 60.00m, Stock = 200, CategoryId = categories[2].Id },
            new() { Code = "BEB-02", Name = "Cerveza Presidente", Price = 180.00m, Stock = 120, CategoryId = categories[2].Id },
            new() { Code = "BEB-03", Name = "Agua Mineral", Price = 40.00m, Stock = 300, CategoryId = categories[2].Id },
            new() { Code = "POS-01", Name = "Flan de Leche", Price = 120.00m, Stock = 40, CategoryId = categories[3].Id }
        };
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // 4. Seed Tables
        var tables = Enumerable.Range(1, 10).Select(i => new TableEntity 
        { 
            Name = $"Mesa {i}", 
            Status = TableStatus.Available 
        }).ToList();
        context.Tables.AddRange(tables);
        await context.SaveChangesAsync();

        // 5. Seed Orders (> 50 orders, last 3 months)
        var orders = new List<OrderEntity>();
        var startDate = DateTimeOffset.UtcNow.AddMonths(-3);
        
        for (int i = 0; i < 60; i++)
        {
            // Distribution: some days more, some less
            var daysToAdd = random.Next(0, 90);
            var stamp = startDate.AddDays(daysToAdd).AddHours(random.Next(8, 22));
            
            var table = tables[random.Next(tables.Count)];
            var waiter = users[1]; // server

            var order = new OrderEntity
            {
                TableId = table.Id,
                UserId = waiter.UserId,
                Stamp = stamp,
                Status = i % 10 == 0 ? OrderStatus.Pending : OrderStatus.Completed,
                PaymentStatus = i % 10 == 0 ? PaymentStatus.Pending : PaymentStatus.Paid,
                OrderDetails = []
            };

            // Add 1 to 4 products per order
            int productCount = random.Next(1, 5);
            decimal orderSubtotal = 0;

            for (int j = 0; j < productCount; j++)
            {
                var product = products[random.Next(products.Count)];
                var quantity = (uint)random.Next(1, 3);
                var subtotal = product.Price * quantity;
                
                order.OrderDetails.Add(new OrderDetailEntity
                {
                    ProductId = product.Id,
                    Quantity = quantity,
                    Price = product.Price,
                    SubTotal = subtotal
                });
                
                orderSubtotal += subtotal;
            }

            // Calculations: ITBIS (18%) and Tip (10%)
            var itbis = orderSubtotal * 0.18m;
            var tip = orderSubtotal * 0.10m;
            order.TotalAmount = (double)(orderSubtotal + itbis + tip);

            orders.Add(order);
        }

        context.Orders.AddRange(orders);
        await context.SaveChangesAsync();
    }
}
