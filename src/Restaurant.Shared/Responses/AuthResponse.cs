namespace Restaurant.Shared.Responses;

public record AuthResponse(
    string Token, 
    DateTime ExpiresAt, 
    UserResponse User
);
