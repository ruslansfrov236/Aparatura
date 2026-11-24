public sealed class MessageView : BaseEntity
{
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }

    public bool IsReplied { get; set; }
    public DateTime? RepliedAt { get; set; }
    public AppUser User { get; set; }
    public string UserId { get; set; }
    public Guid MessageId { get; set; }
    public Message Message { get; set; } = null!;
}