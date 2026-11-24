namespace aparatura.entity.Dto;

public sealed record CreateDisplayValueDto(string title, string value, DisplayValueType ValueType);
public sealed record UpdateDisplayValueDto(string id , string title, string value , DisplayValueType ValueType);
