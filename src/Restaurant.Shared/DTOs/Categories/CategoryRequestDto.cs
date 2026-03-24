using System.ComponentModel.DataAnnotations;

namespace Restaurant.Shared.DTOs.Categories;

public record CategoryRequestDto(
    [Required][MinLength(2)][MaxLength(20)] string Code,
    [Required][MinLength(3)][MaxLength(50)] string Name
);
