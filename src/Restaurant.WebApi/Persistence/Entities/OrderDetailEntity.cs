using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("order_details")]
public class OrderDetailEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint Id { get; set; }
    
    [Required]
    public uint OrderId { get; set; }
    
    [Required]
    public uint ProductId { get; set; }
    
    [Required]
    public uint Quantity { get; set; }
    
    [Required]
    public decimal Price { get; set; }
    
    [Required]
    public decimal SubTotal { get; set; }
    
    [ForeignKey(nameof(OrderId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public OrderEntity Order { get; set; } = null!;
    
    [ForeignKey(nameof(ProductId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public ProductEntity Product { get; set; } = null!;
}