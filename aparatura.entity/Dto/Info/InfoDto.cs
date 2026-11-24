namespace aparatura.entity.Dto
{
    public sealed record CreateInfoDto(string? content, string title , string desc, InfoType InfoType);
    public sealed record UpdateInfoDto(string id, string? content, string title, string desc, InfoType InfoType);
}
