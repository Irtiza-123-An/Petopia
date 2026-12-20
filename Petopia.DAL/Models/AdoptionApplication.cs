namespace Petopia.DAL.Models;

public class AdoptionApplication
{
    public int Id { get; set; }

    public int PetId { get; set; }
    public Pet? Pet { get; set; }

    public int ApplicantUserId { get; set; }
    public User? ApplicantUser { get; set; }

    public string Status { get; set; } = "Pending";
    public string Notes { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}