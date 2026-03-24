using Restaurant.Shared.DTOs.Products;
using Restaurant.WebApi.Persistence.Entities;

namespace Restaurant.WebApi.Mappers;

public static class ProductMapper
{
    public static ProductResponseDto ToResponse(ProductEntity entity) =>
        new(
            entity.Id, 
            entity.Code, 
            entity.Name, 
            entity.Stock, 
            entity.Price, 
            entity.CategoryId, 
            entity.Category?.Name ?? string.Empty
        );

    public static ProductEntity ToEntity(CreateProductRequestDto requestDto) =>
        new()
        {
            Code = requestDto.Code,
            Name = requestDto.Name,
            Stock = requestDto.Stock,
            Price = requestDto.Price,
            CategoryId = requestDto.CategoryId
        };

    public static void ApplyUpdate(ProductEntity existing, UpdateProductRequestDto requestDto)
    {
        existing.Code = requestDto.Code;
        existing.Name = requestDto.Name;
        existing.Stock = requestDto.Stock;
        existing.Price = requestDto.Price;
        existing.CategoryId = requestDto.CategoryId;
    }
}
