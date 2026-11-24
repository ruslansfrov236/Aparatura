namespace aparatura.entity.Entity;

public sealed class WhyChoose:BaseEntity
{
    public string Title { get; set; }= null!;
    public string Content { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Voice { get; set; }
}