namespace Restaurant.WebApi.DTOs.Orders;

public class PendingOrderResponseDto
{
    public uint Id { get; set; }
    public required string TableName { get; set; }
    public required string WaiterName { get; set; }
    public double TotalAmount { get; set; }
    public required string Status { get; set; }
    public DateTimeOffset Stamp { get; set; }
    public List<PendingOrderDetailDto> Details { get; set; } = [];
}

public class PendingOrderDetailDto
{
    public required string ProductName { get; set; }
    public uint Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal SubTotal { get; set; }
}