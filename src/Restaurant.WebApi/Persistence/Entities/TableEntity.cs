using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Restaurant.Shared.Enums;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("tables")]
public class TableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint Id { get; set; }
    
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Name { get; set; }
    
    [Required]
    public TableStatus Status { get; set; }
    
    public List<OrderEntity> Orders { get; set; } = [];
}