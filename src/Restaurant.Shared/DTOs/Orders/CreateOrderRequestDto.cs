namespace Restaurant.Shared.DTOs.Orders;

/// <summary>
/// Datos necesarios para crear un nuevo pedido desde el cliente.
/// </summary>
public class CreateOrderRequestDto
{
    public uint TableId { get; set; }
    public uint UserId  { get; set; }
    public List<CreateOrderDetailDto> Details { get; set; } = [];
}

/// <summary>
/// Detalle de un producto incluido en la orden.
/// </summary>
public class CreateOrderDetailDto
{
    public uint    ProductId { get; set; }
    public uint    Quantity  { get; set; }
    public decimal Price     { get; set; }
}
