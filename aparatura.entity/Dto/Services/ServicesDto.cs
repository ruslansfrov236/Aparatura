namespace aparatura.entity.Dto;

public record CreateServicesDto(string iconUrl , string title , string description);
public record UpdateServicesDto(string id,string iconUrl , string title , string description);
