namespace Restaurant.Shared.DTOs.Orders;

public class OrderResponseDto
{
    public uint Id { get; set; }
    public uint TableId { get; set; }
    public required string TableName { get; set; }
    public uint UserId { get; set; }
    public required string UserFullName { get; set; }
    public double TotalAmount { get; set; }
    public required string Status { get; set; }
    public required string PaymentStatus { get; set; }
    public DateTimeOffset Stamp { get; set; }
}
