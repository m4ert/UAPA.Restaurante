using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("products")]
public class ProductEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint Id { get; set; }
    
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Name { get; set; }
    
    [Required]
    [Range(0, float.MaxValue)]
    public float Price { get; set; }
    
    [Required]
    [Range(0, UInt32.MaxValue)]
    public uint Quantity { get; set; }
    
    public List<OrderDetailEntity> OrderDetails { get; set; } = [];
}