using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagerApp.Entities;

[Table("USERS")]
public class User
{
    [Key]
    [Column("ID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("ROLE")]
    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;

    [Column("FULL_NAME")]
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Column("LOGIN")]
    [Required]
    [MaxLength(100)]
    public string Login { get; set; } = string.Empty;

    [Column("PASSWORD")]
    [Required]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}
