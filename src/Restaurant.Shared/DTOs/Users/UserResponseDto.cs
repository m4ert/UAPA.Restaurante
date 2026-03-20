using Restaurant.Shared.Enums;

namespace Restaurant.Shared.DTOs.Users;

public record UserResponseDto(
    uint UserId, 
    string FullName, 
    string Username, 
    UserRole Role, 
    bool IsActive
);
