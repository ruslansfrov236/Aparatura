namespace aparatura.entity.Entity;

public sealed class MessageValue:BaseEntity
{
    public string FullNameTitle { get; set; } = null!;
    public string EmailTitle { get; set; } = null!;
    public string PhoneTitle { get; set; } = null!;
    public string MessageTitle { get; set; } = null!;
}