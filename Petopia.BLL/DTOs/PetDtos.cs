using System.ComponentModel.DataAnnotations;

namespace Petopia.BLL.DTOs;

// Intentionally excludes Status so adoption/status transitions stay controlled by BLL/API rules.
public class UpdatePetDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 600, ErrorMessage = "Age (in months) must be between 0 and 600.")]
    public int Age { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Breed { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Gender { get; set; } = "Unknown";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a valid category id.")]
    public int CategoryId { get; set; }
}

public class CreatePetDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    // Age in months (0 to 600 = 50 years).
    [Range(0, 600, ErrorMessage = "Age (in months) must be between 0 and 600.")]
    public int Age { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Breed { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Gender { get; set; } = "Unknown";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a valid category id.")]
    public int CategoryId { get; set; }
}

/// <summary>
/// Optional filters for GET /api/pets. Every filter can be combined with the others.
/// </summary>
public class PetQueryParameters
{
    public int? CategoryId { get; set; }

    // Partial, case-insensitive match (e.g. "pers" finds "Persian").
    [StringLength(100)]
    public string? Breed { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    // Ages are in months.
    [Range(0, 600)]
    public int? MinAge { get; set; }

    [Range(0, 600)]
    public int? MaxAge { get; set; }

    [Range(1, 1_000_000, ErrorMessage = "pageNumber must be 1 or greater.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "pageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}

public class PetResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Age in months.
    public int Age { get; set; }

    public string Breed { get; set; } = string.Empty;

    public string Gender { get; set; } = "Unknown";

    public string? Description { get; set; }

    public string Status { get; set; } = "Available";

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;
}