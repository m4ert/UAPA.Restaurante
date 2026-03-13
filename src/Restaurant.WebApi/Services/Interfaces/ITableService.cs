using Restaurant.Shared.DTOs.Tables;

namespace Restaurant.WebApi.Services.Interfaces;

public interface ITableService
{
    Task<List<TableResponseDto>> GetAllTablesAsync();
    Task<List<TableResponseDto>> GetOccupiedTablesAsync();
}