namespace aparatura.entity.Dto;

public record CreateMessageDto(string FullName,  string Phone , string Email ,string Value);
public record MessageDto(Guid id , string FullName,  string Phone , string Email ,string Value, bool IsRead , DateTime? ReadAt, bool IsReplied ,DateTime? RepliedAt);

