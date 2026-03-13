using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Tables;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Persistence;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Services;

public class TableService : ITableService
{
    private readonly AppDbContext _context;

    public TableService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TableResponseDto>> GetAllTablesAsync()
    {
        return await _context.Tables
            .Select(t => new TableResponseDto
            {
                Id = t.Id,
                Name = t.Name,
                Status = t.Status.ToString()
            })
            .ToListAsync();
    }

    public async Task<List<TableResponseDto>> GetOccupiedTablesAsync()
    {
        return await _context.Tables
            .Where(t => t.Status == TableStatus.Occupied)
            .Select(t => new TableResponseDto
            {
                Id = t.Id,
                Name = t.Name,
                Status = t.Status.ToString()
            })
            .ToListAsync();
    }
}