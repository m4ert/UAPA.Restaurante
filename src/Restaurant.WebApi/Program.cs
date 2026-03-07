using Microsoft.EntityFrameworkCore;
using Restaurant.WebApi.Persistence;
using Aspire.Npgsql.EntityFrameworkCore.PostgreSQL;
using Restaurant.WebApi.Services;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        // Add services to the container.
        builder.AddNpgsqlDbContext<AppDbContext>("prg3", settings =>
        {
            settings.DisableRetry = true; // Retry handled by Resiliency
        });
        
        builder.Services.AddControllers();
        builder.Services.AddScoped<ITableService, TableService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        // Automatically execute the pending migrations
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.Migrate(); 
        }
        
        app.Run();
    }
}