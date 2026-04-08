using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Products;
using Restaurant.WebApi.Mappers;
using Restaurant.WebApi.Persistence;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken token)
    {
        var products = await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Select(p => ProductMapper.ToResponse(p))
            .ToListAsync(token);

        return Ok(products);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetByIdAsync(long id, CancellationToken token)
    {
        var product = await context.Products.AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == (uint)id, token);

        return product is null ? NotFound() : Ok(ProductMapper.ToResponse(product));
    }

    [HttpGet("by-code/{code}")]
    public async Task<IActionResult> GetByCodeAsync(string code, CancellationToken token)
    {
        var product = await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Code == code, token);

        return product is null ? NotFound() : Ok(ProductMapper.ToResponse(product));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateProductRequestDto requestDto, CancellationToken token)
    {
        bool categoryExists = await context.Categories.AnyAsync(c => c.Id == requestDto.CategoryId, token);
        if (!categoryExists)
            return BadRequest(new { message = "Category not found." });

        var entity = ProductMapper.ToEntity(requestDto);
        context.Products.Add(entity);
        await context.SaveChangesAsync(token);

        // Fetch again to include category for the response
        await context.Entry(entity).Reference(e => e.Category).LoadAsync(token);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = entity.Id }, ProductMapper.ToResponse(entity));
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateAsync(long id, [FromBody] UpdateProductRequestDto requestDto, CancellationToken token)
    {
        var entity = await context.Products
            .FirstOrDefaultAsync(p => p.Id == (uint)id, token);

        if (entity is null)
            return NotFound();

        bool categoryExists = await context.Categories.AnyAsync(c => c.Id == requestDto.CategoryId, token);
        if (!categoryExists)
            return BadRequest(new { message = "Category not found." });

        ProductMapper.ApplyUpdate(entity, requestDto);
        await context.SaveChangesAsync(token);

        // Fetch again to include category for the response
        await context.Entry(entity).Reference(e => e.Category).LoadAsync(token);

        return Ok(ProductMapper.ToResponse(entity));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteAsync(long id, CancellationToken token)
    {
        var entity = await context.Products
            .FirstOrDefaultAsync(p => p.Id == (uint)id, token);

        if (entity is null)
            return NotFound();

        context.Products.Remove(entity);
        await context.SaveChangesAsync(token);

        return NoContent();
    }
}
