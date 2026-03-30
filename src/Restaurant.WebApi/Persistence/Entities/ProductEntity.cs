using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("products")]
public class ProductEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint Id { get; set; }
    
    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    
    [Required]
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Required]
    public uint CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public CategoryEntity Category { get; set; } = null!;
    
    public List<OrderDetailEntity> OrderDetails { get; set; } = [];
}