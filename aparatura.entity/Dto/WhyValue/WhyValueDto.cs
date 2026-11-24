namespace aparatura.entity.Dto;

public sealed record CreateWhyValueDto(string value , string name , List<Guid> BrandId);
public sealed record UpdateWhyValueDto(string id ,string value , string name , List<Guid> BrandId);
