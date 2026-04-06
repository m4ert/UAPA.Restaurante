using Restaurant.Shared.DTOs.Auth;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Products;
using Restaurant.Shared.DTOs.Users;

namespace Restaurant.Client.Services;

public interface IApiService
{
    // Auth
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
    
    // Products
    Task<List<ProductResponseDto>> GetProductsAsync();
    Task<bool> CreateProductAsync(CreateProductRequestDto request);
    Task<bool> UpdateProductAsync(uint id, UpdateProductRequestDto request);
    
    // Users
    Task<List<UserResponseDto>> GetUsersAsync();
    Task<bool> CreateUserAsync(CreateUserRequestDto request);
    Task<bool> DeleteUserAsync(uint id);
    
    // Categories
    Task<List<CategoryResponseDto>> GetCategoriesAsync();
}
