using System.ComponentModel.DataAnnotations;

namespace Restaurant.Shared.DTOs.Products;

public record CreateProductRequestDto(
    [Required][MaxLength(20)] string Code,
    [Required][MaxLength(50)] string Name,
    [Required][Range(0, int.MaxValue)] int Stock,
    [Required][Range(0, double.MaxValue)] decimal Price,
    [Required] uint CategoryId
);
