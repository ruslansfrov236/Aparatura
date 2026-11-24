namespace aparatura.entity.Dto;

public sealed record CreateWhyChooseDto(string title , string content, string desc, int voice);
public sealed record UpdateWhyChooseDto(string id,string title , string content, string desc, int voice);
