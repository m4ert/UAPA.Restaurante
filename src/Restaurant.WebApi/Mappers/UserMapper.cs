using Microsoft.AspNetCore.Identity;
using Restaurant.Shared.Requests;
using Restaurant.Shared.Responses;
using Restaurant.WebApi.Persistence.Entities;

namespace Restaurant.WebApi.Mappers;

public static class UserMapper
{
    private static readonly PasswordHasher<UserEntity> Hasher = new();

    public static UserResponse ToResponse(UserEntity entity) =>
        new(entity.UserId, entity.FullName, entity.Username, entity.Role, entity.IsActive);

    public static UserEntity ToEntity(CreateUserRequest request)
    {
        var entity = new UserEntity
        {
            FullName = request.FullName,
            Username = request.Username,
            IsActive = true,
            Role = request.Role,
            Password = string.Empty
        };
        entity.Password = Hasher.HashPassword(entity, request.Password);
        return entity;
    }

    /// <param name="existing">Entidad existente a mutar en-place.</param>
    /// <param name="request">DTO con los nuevos valores.</param>
    public static void ApplyUpdate(UserEntity existing, UpdateUserRequest request)
    {
        existing.FullName = request.FullName;
        existing.Username = request.Username;
        existing.Role = request.Role;
        existing.IsActive = request.IsActive;

        if (request.Password is not null)
            existing.Password = Hasher.HashPassword(existing, request.Password);
    }

    public static bool VerifyPassword(UserEntity entity, string plainPassword) =>
        Hasher.VerifyHashedPassword(entity, entity.Password, plainPassword)
            != PasswordVerificationResult.Failed;
}
