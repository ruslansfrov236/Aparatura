namespace aparatura.entity.Dto;

public record LoginDto(
    string Email,
    string Password,
    int accessTokenLifeTimeInMinutes
);
