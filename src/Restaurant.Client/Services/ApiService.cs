using System.Net.Http.Json;
using Restaurant.Shared.DTOs.Products;

namespace Restaurant.Client.Services;

public class ApiService(HttpClient http) : IApiService
{
    public async Task<List<ProductResponseDto>> GetProductsAsync()
    {
        try
        {
            var products = await http.GetFromJsonAsync<List<ProductResponseDto>>("Product");
            return products ?? [];
        }
        catch (Exception ex)
        {
            // In a real app, we might log this or handle it more gracefully
            Console.WriteLine($"Error fetching products: {ex.Message}");
            return [];
        }
    }
}
