using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Tables;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Persistence;
using Restaurant.WebApi.Persistence.Entities;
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

    /// <summary>
    /// Smart reset: removes only Available (free) tables beyond the desired count,
    /// and creates new tables if needed. Tables with active orders are never removed.
    /// </summary>
    public async Task<(bool Success, string Message)> ResetTableCountAsync(int count)
    {
        if (count < 1 || count > 100)
            return (false, "La cantidad de mesas debe estar entre 1 y 100.");

        var allTables = await _context.Tables.ToListAsync();
        int current = allTables.Count;

        if (count > current)
        {
            // Add missing tables
            var newTables = Enumerable.Range(current + 1, count - current)
                .Select(i => new TableEntity { Name = $"Mesa {i}", Status = TableStatus.Available })
                .ToList();
            _context.Tables.AddRange(newTables);
            await _context.SaveChangesAsync();
            return (true, $"Se agregaron {count - current} mesa(s). Total: {count}.");
        }
        else if (count < current)
        {
            // Remove only Available tables from the end (highest numbered first)
            var freeTables = allTables
                .Where(t => t.Status == TableStatus.Available)
                .OrderByDescending(t => t.Id)
                .Take(current - count)
                .ToList();

            if (freeTables.Count == 0)
                return (false, "No hay mesas disponibles para eliminar. Todas tienen órdenes activas.");

            _context.Tables.RemoveRange(freeTables);
            await _context.SaveChangesAsync();
            int removed = freeTables.Count;
            int remaining = allTables.Count - removed;
            return (true, $"Se eliminaron {removed} mesa(s) libre(s). Total actual: {remaining}.");
        }

        return (true, "Sin cambios. El número de mesas ya es el indicado.");
    }
}