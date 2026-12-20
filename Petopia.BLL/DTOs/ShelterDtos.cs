namespace Petopia.BLL.DTOs;

public record CreateShelterDto(
    string Name,
    string Address,
    string Phone,
    string Email
);

public record UpdateShelterDto(
    string Name,
    string Address,
    string Phone,
    string Email
);

public record ShelterResponseDto(
    int Id,
    string Name,
    string Address,
    string Phone,
    string Email
);