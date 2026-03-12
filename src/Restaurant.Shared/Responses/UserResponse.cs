using Restaurant.Shared.Enums;

namespace Restaurant.Shared.Responses;

public record UserResponse(
    uint UserId, 
    string FullName, 
    string Username, 
    UserRole Role, 
    bool IsActive
);
