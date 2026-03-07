namespace Restaurant.WebApi.DTOs.Tables;

public class TableResponseDto
{
    public uint Id { get; set; }
    public required string Name { get; set; }
    public required string Status { get; set; }
}