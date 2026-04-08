using System.Net.Http.Json;
using Restaurant.Shared.DTOs.Auth;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.DTOs.Products;
using Restaurant.Shared.DTOs.Reports;
using Restaurant.Shared.DTOs.Tables;
using Restaurant.Shared.DTOs.Users;

namespace Restaurant.Client.Services;

public class ApiService(HttpClient http) : IApiService
{
    // ── Auth ────────────────────────────────────────────────────────────────
    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var response = await http.PostAsJsonAsync("Auth/login", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<AuthResponseDto>()
            : null;
    }

    // ── Products ─────────────────────────────────────────────────────────────
    public async Task<List<ProductResponseDto>> GetProductsAsync()
        => await http.GetFromJsonAsync<List<ProductResponseDto>>("Product") ?? [];

    public async Task<ProductResponseDto?> GetProductByCodeAsync(string code)
    {
        try
        {
            var response = await http.GetAsync($"product/{Uri.EscapeDataString(code)}");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<ProductResponseDto>()
                : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<bool> CreateProductAsync(CreateProductRequestDto request)
    {
        var response = await http.PostAsJsonAsync("Product", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateProductAsync(uint id, UpdateProductRequestDto request)
    {
        var response = await http.PutAsJsonAsync($"Product/{id}", request);
        return response.IsSuccessStatusCode;
    }

    // ── Users ────────────────────────────────────────────────────────────────
    public async Task<List<UserResponseDto>> GetUsersAsync()
        => await http.GetFromJsonAsync<List<UserResponseDto>>("User") ?? [];

    public async Task<bool> CreateUserAsync(CreateUserRequestDto request)
    {
        var response = await http.PostAsJsonAsync("User", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteUserAsync(uint id)
    {
        var response = await http.DeleteAsync($"User/{id}");
        return response.IsSuccessStatusCode;
    }

    // ── Categories ───────────────────────────────────────────────────────────
    public async Task<List<CategoryResponseDto>> GetCategoriesAsync()
        => await http.GetFromJsonAsync<List<CategoryResponseDto>>("category") ?? [];

    // ── Tables ───────────────────────────────────────────────────────────────
    public async Task<List<TableResponseDto>> GetAllTablesAsync()
        => await http.GetFromJsonAsync<List<TableResponseDto>>("api/tables") ?? [];

    // ── Orders ───────────────────────────────────────────────────────────────
    public async Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync()
        => await http.GetFromJsonAsync<List<PendingOrderResponseDto>>("api/orders/pending") ?? [];

    public async Task<double> GetDailySalesTotalAsync()
    {
        var sales = await http.GetFromJsonAsync<List<OrderResponseDto>>("api/orders/daily-sales") ?? [];
        return sales.Sum(o => o.TotalAmount);
    }

    public async Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request)
    {
        var response = await http.PostAsJsonAsync("api/orders", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<OrderResponseDto>()
            : null;
    }

    public async Task<PreCuentaResponseDto?> GetPreCuentaAsync(uint tableId)
    {
        try
        {
            var response = await http.GetAsync($"api/orders/pre-cuenta/{tableId}");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<PreCuentaResponseDto>()
                : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<bool> SendToKitchenAsync(uint orderId)
    {
        var response = await http.PutAsync($"api/orders/{orderId}/send-to-kitchen", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> FacturarAsync(uint orderId)
    {
        var response = await http.PutAsync($"api/orders/{orderId}/facturar", null);
        return response.IsSuccessStatusCode;
    }

    // ── Financial Report ─────────────────────────────────────────────────────
    public async Task<FinancialReportResponse> GetFinancialReportAsync(DateTime desde, DateTime hasta)
    {
        var url = $"api/financialreport?fechaInicio={desde:yyyy-MM-dd}&fechaFin={hasta:yyyy-MM-dd}";
        return await http.GetFromJsonAsync<FinancialReportResponse>(url)
               ?? new FinancialReportResponse([]);
    }
}
