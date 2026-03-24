using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("categories")]
public class CategoryEntity
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint Id { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public List<ProductEntity> Products { get; set; } = [];
}