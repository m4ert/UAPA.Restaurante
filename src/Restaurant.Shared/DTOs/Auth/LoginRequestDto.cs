using System.ComponentModel.DataAnnotations;

namespace Restaurant.Shared.DTOs.Auth;

public record LoginRequestDto(
    [Required][MinLength(3)][MaxLength(50)] string Username,
    [Required][MinLength(8)][MaxLength(100)] string Password
);
