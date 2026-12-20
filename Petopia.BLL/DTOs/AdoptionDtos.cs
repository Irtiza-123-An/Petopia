namespace Petopia.BLL.DTOs;

public record CreateAdoptionDto(
    int PetId,
    string Notes
);

public record UpdateAdoptionStatusDto(
    string Status
);

public record AdoptionResponseDto(
    int Id,
    int PetId,
    int ApplicantUserId,
    string Status,
    string Notes,
    DateTime SubmittedAtUtc
);
