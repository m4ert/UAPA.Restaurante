using Microsoft.AspNetCore.Identity;
using Restaurant.Shared.DTOs.Users;
using Restaurant.WebApi.Persistence.Entities;

namespace Restaurant.WebApi.Mappers;

public static class UserMapper
{
    private static readonly PasswordHasher<UserEntity> Hasher = new();

    public static UserResponseDto ToResponse(UserEntity entity) =>
        new(entity.UserId, entity.FullName, entity.Username, entity.Role, entity.IsActive);

    public static UserEntity ToEntity(CreateUserRequestDto requestDto)
    {
        var entity = new UserEntity
        {
            FullName = requestDto.FullName,
            Username = requestDto.Username,
            IsActive = true,
            Role = requestDto.Role,
            Password = string.Empty
        };
        entity.Password = Hasher.HashPassword(entity, requestDto.Password);
        return entity;
    }

    /// <param name="existing">Entidad existente a mutar en-place.</param>
    /// <param name="requestDto">DTO con los nuevos valores.</param>
    public static void ApplyUpdate(UserEntity existing, UpdateUserRequestDto requestDto)
    {
        existing.FullName = requestDto.FullName;
        existing.Username = requestDto.Username;
        existing.Role = requestDto.Role;
        existing.IsActive = requestDto.IsActive;

        if (requestDto.Password is not null)
            existing.Password = Hasher.HashPassword(existing, requestDto.Password);
    }

    public static bool VerifyPassword(UserEntity entity, string plainPassword) =>
        Hasher.VerifyHashedPassword(entity, entity.Password, plainPassword)
            != PasswordVerificationResult.Failed;
}
