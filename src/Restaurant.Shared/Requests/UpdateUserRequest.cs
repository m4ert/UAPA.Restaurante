using System.ComponentModel.DataAnnotations;
using Restaurant.Shared.Enums;

namespace Restaurant.Shared.Requests;

public record UpdateUserRequest(
    [Required][MinLength(3)][MaxLength(50)] string FullName,
    [Required][MinLength(3)][MaxLength(50)] string Username,
    [MinLength(8)][MaxLength(100)] string? Password,
    [EnumDataType(typeof(UserRole))] UserRole Role,
    bool IsActive
);
