using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petopia.DAL.Models;

[Table("users")]
public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(180)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(40)]
    public string Role { get; set; } = "Adopter";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
