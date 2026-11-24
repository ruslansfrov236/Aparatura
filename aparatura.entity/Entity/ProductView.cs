namespace aparatura.entity.Entity;

public sealed class ProductView:BaseEntity
{
    
   public Product Product { get; set; }
    public Guid ProductId { get; set; }

    public string SessionId { get; set; } = null!;

    public DateTime ViewedAt { get; set; }
}