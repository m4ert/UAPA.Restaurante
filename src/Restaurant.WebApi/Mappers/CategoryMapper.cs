using Restaurant.Shared.DTOs.Categories;
using Restaurant.WebApi.Persistence.Entities;

namespace Restaurant.WebApi.Mappers;

public static class CategoryMapper
{
    public static CategoryResponseDto ToResponse(CategoryEntity entity) =>
        new(entity.Id, entity.Code, entity.Name);

    public static CategoryEntity ToEntity(CategoryRequestDto requestDto) =>
        new()
        {
            Code = requestDto.Code,
            Name = requestDto.Name
        };

    public static void ApplyUpdate(CategoryEntity existing, CategoryRequestDto requestDto)
    {
        existing.Code = requestDto.Code;
        existing.Name = requestDto.Name;
    }
}
