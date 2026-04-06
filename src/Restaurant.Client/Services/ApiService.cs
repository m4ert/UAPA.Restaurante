using System.Net.Http.Json;
using Restaurant.Shared.DTOs.Auth;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Products;
using Restaurant.Shared.DTOs.Users;

namespace Restaurant.Client.Services;

public class ApiService(HttpClient http) : IApiService
{
    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var response = await http.PostAsJsonAsync("Auth/login", request);
        return response.IsSuccessStatusCode 
            ? await response.Content.ReadFromJsonAsync<AuthResponseDto>() 
            : null;
    }

    public async Task<List<ProductResponseDto>> GetProductsAsync()
    {
        return await http.GetFromJsonAsync<List<ProductResponseDto>>("Product") ?? [];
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

    public async Task<List<UserResponseDto>> GetUsersAsync()
    {
        return await http.GetFromJsonAsync<List<UserResponseDto>>("User") ?? [];
    }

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

    public async Task<List<CategoryResponseDto>> GetCategoriesAsync()
    {
        return await http.GetFromJsonAsync<List<CategoryResponseDto>>("Category") ?? [];
    }
}
