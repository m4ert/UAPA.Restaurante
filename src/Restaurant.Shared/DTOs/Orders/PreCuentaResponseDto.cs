namespace Restaurant.Shared.DTOs.Orders;

public class PreCuentaResponseDto
{
    public uint OrderId { get; set; }
    public required string TableName { get; set; }
    public required string WaiterName { get; set; }
    public DateTimeOffset Stamp { get; set; }
    public List<PreCuentaDetailDto> Details { get; set; } = [];
    public decimal SubTotal { get; set; }
    public decimal Itbis { get; set; }
    public decimal Propina { get; set; }
    public decimal Total { get; set; }
}

public class PreCuentaDetailDto
{
    public required string ProductName { get; set; }
    public uint Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal SubTotal { get; set; }
}
