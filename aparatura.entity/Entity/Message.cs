namespace aparatura.entity.Entity;

public sealed class Message:BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Value { get; set; } = null!;
    
    public List<MessageView> MessageViews { get; set; }
    
}