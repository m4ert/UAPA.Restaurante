using Restaurant.Shared.DTOs.Users;

namespace Restaurant.Shared.DTOs.Auth;

public record AuthResponseDto(
    string Token, 
    DateTime ExpiresAt, 
    UserResponseDto User
);
