using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.Enums;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("orders")]
public class OrderEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint Id { get; set; }
    
    [Required]
    public uint TableId { get; set; }
    
    [Required]
    public uint UserId { get; set; }
    
    [Required]
    public double TotalAmount { get; set; }
    
    [Required]
    public OrderStatus Status { get; set; }
    
    [Required]
    public PaymentStatus PaymentStatus { get; set; }
    
    [Required]
    public DateTimeOffset Stamp { get; set; } = DateTimeOffset.UtcNow;
    
    [ForeignKey(nameof(TableId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public TableEntity Table { get; set; } = null!;
    
    [ForeignKey(nameof(UserId))]
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public UserEntity User { get; set; } = null!;

    public List<OrderDetailEntity> OrderDetails { get; set; } = [];

}