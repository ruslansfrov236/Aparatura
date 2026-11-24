namespace aparatura.entity.Entity;

public sealed class ContactEmail : BaseEntity
{
    public string Email { get; set; }

    public Guid ContactId { get; set; }
    public Contact Contact { get; set; }
}