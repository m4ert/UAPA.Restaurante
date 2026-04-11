using Restaurant.Shared.DTOs.Auth;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Notifications;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.DTOs.Products;
using Restaurant.Shared.DTOs.Reports;
using Restaurant.Shared.DTOs.Tables;
using Restaurant.Shared.DTOs.Users;

namespace Restaurant.Client.Services;

public interface IApiService
{
    // Auth
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);

    // Products
    Task<List<ProductResponseDto>> GetProductsAsync();
    Task<ProductResponseDto?> GetProductByCodeAsync(string code);
    Task<bool> CreateProductAsync(CreateProductRequestDto request);
    Task<bool> UpdateProductAsync(uint id, UpdateProductRequestDto request);

    // Users
    Task<List<UserResponseDto>> GetUsersAsync();
    Task<bool> CreateUserAsync(CreateUserRequestDto request);
    Task<bool> DeleteUserAsync(uint id);

    // Categories
    Task<List<CategoryResponseDto>> GetCategoriesAsync();
    Task<CategoryResponseDto?> CreateCategoryAsync(CategoryRequestDto request);
    Task<CategoryResponseDto?> UpdateCategoryAsync(uint id, CategoryRequestDto request);
    Task<bool> DeleteCategoryAsync(uint id);

    // Tables
    Task<List<TableResponseDto>> GetAllTablesAsync();
    Task<bool> ResetTableCountAsync(int count);

    // Orders
    Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync();
    Task<List<PendingOrderResponseDto>> GetKitchenOrdersAsync();
    Task<double> GetDailySalesTotalAsync();
    Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request);
    Task<PreCuentaResponseDto?> GetPreCuentaAsync(uint tableId);
    Task<bool> SendToKitchenAsync(uint orderId);
    Task<bool> FacturarAsync(uint orderId);
    Task<bool> UpdateOrderStatusAsync(uint orderId, string status);

    // Notifications
    Task<List<NotificationResponseDto>> GetNotificationsAsync();

    // Financial Report
    Task<FinancialReportResponse> GetFinancialReportAsync(DateTime desde, DateTime hasta);
}
