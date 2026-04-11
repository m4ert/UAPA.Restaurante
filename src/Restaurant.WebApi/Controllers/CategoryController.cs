using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.WebApi.Mappers;
using Restaurant.WebApi.Persistence;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class CategoryController(AppDbContext context) : ControllerBase
{
    // GET — all authenticated roles
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken token)
    {
        var categories = await context.Categories
            .AsNoTracking()
            .Select(c => CategoryMapper.ToResponse(c))
            .ToListAsync(token);

        return Ok(categories);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetByIdAsync(long id, CancellationToken token)
    {
        var category = await context.Categories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == (uint)id, token);

        return category is null ? NotFound() : Ok(CategoryMapper.ToResponse(category));
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchAsync([FromQuery] string name, CancellationToken token)
    {
        var categories = await context.Categories
            .AsNoTracking()
            .Where(c => c.Name.Contains(name))
            .Select(c => CategoryMapper.ToResponse(c))
            .ToListAsync(token);

        return Ok(categories);
    }

    // POST/PUT/DELETE — Administrator only
    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> CreateAsync([FromBody] CategoryRequestDto requestDto, CancellationToken token)
    {
        var entity = CategoryMapper.ToEntity(requestDto);
        context.Categories.Add(entity);
        await context.SaveChangesAsync(token);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = entity.Id }, CategoryMapper.ToResponse(entity));
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> UpdateAsync(long id, [FromBody] CategoryRequestDto requestDto, CancellationToken token)
    {
        var entity = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == (uint)id, token);

        if (entity is null)
            return NotFound();

        CategoryMapper.ApplyUpdate(entity, requestDto);
        await context.SaveChangesAsync(token);

        return Ok(CategoryMapper.ToResponse(entity));
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> DeleteAsync(long id, CancellationToken token)
    {
        var entity = await context.Categories
            .FirstOrDefaultAsync(c => c.Id == (uint)id, token);

        if (entity is null)
            return NotFound();

        context.Categories.Remove(entity);
        await context.SaveChangesAsync(token);

        return NoContent();
    }
}
