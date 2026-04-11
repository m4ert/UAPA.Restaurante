using System.Net.Http.Headers;
using System.Net.Http.Json;
using Restaurant.Shared.DTOs.Auth;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Notifications;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.DTOs.Products;
using Restaurant.Shared.DTOs.Reports;
using Restaurant.Shared.DTOs.Tables;
using Restaurant.Shared.DTOs.Users;

namespace Restaurant.Client.Services;

public class ApiService(HttpClient http, SessionContext session) : IApiService
{
    // ── JWT header helper ─────────────────────────────────────────────────────
    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(session.Token))
            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", session.Token);
    }

    // ── Auth ──────────────────────────────────────────────────────────────────
    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        // Login doesn't need auth header
        var response = await http.PostAsJsonAsync("Auth/login", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<AuthResponseDto>()
            : null;
    }

    // ── Products ──────────────────────────────────────────────────────────────
    public async Task<List<ProductResponseDto>> GetProductsAsync()
    {
        SetAuthHeader();
        return await http.GetFromJsonAsync<List<ProductResponseDto>>("Product") ?? [];
    }

    public async Task<ProductResponseDto?> GetProductByCodeAsync(string code)
    {
        SetAuthHeader();
        try
        {
            var response = await http.GetAsync($"product/by-code/{Uri.EscapeDataString(code)}");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<ProductResponseDto>()
                : null;
        }
        catch (HttpRequestException) { return null; }
    }

    public async Task<bool> CreateProductAsync(CreateProductRequestDto request)
    {
        SetAuthHeader();
        var response = await http.PostAsJsonAsync("Product", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateProductAsync(uint id, UpdateProductRequestDto request)
    {
        SetAuthHeader();
        var response = await http.PutAsJsonAsync($"Product/{id}", request);
        return response.IsSuccessStatusCode;
    }

    // ── Users ─────────────────────────────────────────────────────────────────
    public async Task<List<UserResponseDto>> GetUsersAsync()
    {
        SetAuthHeader();
        return await http.GetFromJsonAsync<List<UserResponseDto>>("User") ?? [];
    }

    public async Task<bool> CreateUserAsync(CreateUserRequestDto request)
    {
        SetAuthHeader();
        var response = await http.PostAsJsonAsync("User", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteUserAsync(uint id)
    {
        SetAuthHeader();
        var response = await http.DeleteAsync($"User/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Categories ────────────────────────────────────────────────────────────
    public async Task<List<CategoryResponseDto>> GetCategoriesAsync()
    {
        SetAuthHeader();
        return await http.GetFromJsonAsync<List<CategoryResponseDto>>("category") ?? [];
    }

    public async Task<CategoryResponseDto?> CreateCategoryAsync(CategoryRequestDto request)
    {
        SetAuthHeader();
        var response = await http.PostAsJsonAsync("category", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<CategoryResponseDto>()
            : null;
    }

    public async Task<CategoryResponseDto?> UpdateCategoryAsync(uint id, CategoryRequestDto request)
    {
        SetAuthHeader();
        var response = await http.PutAsJsonAsync($"category/{id}", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<CategoryResponseDto>()
            : null;
    }

    public async Task<bool> DeleteCategoryAsync(uint id)
    {
        SetAuthHeader();
        var response = await http.DeleteAsync($"category/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Tables ────────────────────────────────────────────────────────────────
    public async Task<List<TableResponseDto>> GetAllTablesAsync()
    {
        SetAuthHeader();
        return await http.GetFromJsonAsync<List<TableResponseDto>>("api/tables") ?? [];
    }

    public async Task<bool> ResetTableCountAsync(int count)
    {
        SetAuthHeader();
        var response = await http.PostAsJsonAsync("api/tables/reset-count", new { Count = count });
        return response.IsSuccessStatusCode;
    }

    // ── Orders ────────────────────────────────────────────────────────────────
    public async Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync()
    {
        SetAuthHeader();
        return await http.GetFromJsonAsync<List<PendingOrderResponseDto>>("api/orders/pending") ?? [];
    }

    public async Task<List<PendingOrderResponseDto>> GetKitchenOrdersAsync()
    {
        SetAuthHeader();
        return await http.GetFromJsonAsync<List<PendingOrderResponseDto>>("api/orders/kitchen") ?? [];
    }

    public async Task<double> GetDailySalesTotalAsync()
    {
        SetAuthHeader();
        var sales = await http.GetFromJsonAsync<List<OrderResponseDto>>("api/orders/daily-sales") ?? [];
        return sales.Sum(o => o.TotalAmount);
    }

    public async Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request)
    {
        SetAuthHeader();
        var response = await http.PostAsJsonAsync("api/orders", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<OrderResponseDto>()
            : null;
    }

    public async Task<PreCuentaResponseDto?> GetPreCuentaAsync(uint tableId)
    {
        SetAuthHeader();
        try
        {
            var response = await http.GetAsync($"api/orders/pre-cuenta/{tableId}");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<PreCuentaResponseDto>()
                : null;
        }
        catch (HttpRequestException) { return null; }
    }

    public async Task<bool> SendToKitchenAsync(uint orderId)
    {
        SetAuthHeader();
        var response = await http.PutAsync($"api/orders/{orderId}/send-to-kitchen", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> FacturarAsync(uint orderId)
    {
        SetAuthHeader();
        var response = await http.PutAsync($"api/orders/{orderId}/facturar", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateOrderStatusAsync(uint orderId, string status)
    {
        SetAuthHeader();
        var response = await http.PutAsJsonAsync($"api/orders/{orderId}/status",
            new UpdateOrderStatusRequestDto(status));
        return response.IsSuccessStatusCode;
    }

    // ── Notifications ─────────────────────────────────────────────────────────
    public async Task<List<NotificationResponseDto>> GetNotificationsAsync()
    {
        SetAuthHeader();
        try
        {
            return await http.GetFromJsonAsync<List<NotificationResponseDto>>("api/Notifications") ?? [];
        }
        catch (HttpRequestException) { return []; }
    }

    // ── Financial Report ──────────────────────────────────────────────────────
    public async Task<FinancialReportResponse> GetFinancialReportAsync(DateTime desde, DateTime hasta)
    {
        SetAuthHeader();
        var url = $"api/financialreport?fechaInicio={desde:yyyy-MM-dd}&fechaFin={hasta:yyyy-MM-dd}";
        return await http.GetFromJsonAsync<FinancialReportResponse>(url)
               ?? new FinancialReportResponse([]);
    }
}
