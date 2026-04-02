using Restaurant.Shared.DTOs.Products;

namespace Restaurant.Client.Services;

public interface IApiService
{
    Task<List<ProductResponseDto>> GetProductsAsync();
}
