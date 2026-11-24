namespace aparatura.entity.Dto;

public sealed record CreateMessageValueDto(string FullNameTitle  ,string EmailTitle ,string PhoneTitle ,string MessageTitle);
public sealed record UpdateMessageValueDto(string id,string FullNameTitle  ,string EmailTitle ,string PhoneTitle ,string MessageTitle);
