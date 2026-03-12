using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.Requests;
using Restaurant.WebApi.Mappers;
using Restaurant.WebApi.Persistence;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
//[Authorize]
public class UserController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken token)
    {
        var users = await context.Users
            .AsNoTracking()
            .Select(u => UserMapper.ToResponse(u))
            .ToListAsync(token);

        return Ok(users);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetByIdAsync(long id, CancellationToken token)
    {
        var user = await context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == (uint)id, token);

        return user is null ? NotFound() : Ok(UserMapper.ToResponse(user));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateUserRequest request, CancellationToken token)
    {
        bool usernameExists = await context.Users
            .AnyAsync(u => u.Username == request.Username, token);

        if (usernameExists)
            return Conflict(new { message = "Username already taken." });

        var entity = UserMapper.ToEntity(request);
        context.Users.Add(entity);
        await context.SaveChangesAsync(token);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = entity.UserId }, UserMapper.ToResponse(entity));
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateAsync(long id, [FromBody] UpdateUserRequest request, CancellationToken token)
    {
        var entity = await context.Users
            .FirstOrDefaultAsync(u => u.UserId == (uint)id, token);

        if (entity is null)
            return NotFound();

        bool usernameConflict = await context.Users
            .AnyAsync(u => u.Username == request.Username && u.UserId != (uint)id, token);

        if (usernameConflict)
            return Conflict(new { message = "Username already taken." });

        UserMapper.ApplyUpdate(entity, request);
        await context.SaveChangesAsync(token);

        return Ok(UserMapper.ToResponse(entity));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteAsync(long id, CancellationToken token)
    {
        var entity = await context.Users
            .FirstOrDefaultAsync(u => u.UserId == (uint)id, token);

        if (entity is null)
            return NotFound();

        context.Users.Remove(entity);
        await context.SaveChangesAsync(token);

        return NoContent();
    }
}