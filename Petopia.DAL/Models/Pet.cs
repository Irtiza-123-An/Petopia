using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petopia.DAL.Models;

[Table("pets")]
public class Pet
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int AgeMonths { get; set; }

    [MaxLength(20)]
    public string Gender { get; set; } = "Unknown";

    [MaxLength(20)]
    public string Status { get; set; } = "Available";

    [MaxLength(600)]
    public string? Notes { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
