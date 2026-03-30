using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Restaurant.Shared.Enums;

namespace Restaurant.WebApi.Persistence.Entities;

[Table("users")]
public class UserEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public uint UserId { get; set; }
    
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string FullName { get; set; }
    
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Username  { get; set; }
    
    [Required]
    [MinLength(3)]
    [MaxLength(100)]
    public string Password { get; set; }
    
    [Required]
    public bool IsActive { get; set; }
    
    [Required]
    public UserRole Role { get; set; }
    
    public List<OrderEntity> Orders { get; set; } = [];
}