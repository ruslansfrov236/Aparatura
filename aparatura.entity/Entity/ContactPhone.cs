namespace aparatura.entity.Entity;

public sealed class ContactPhone : BaseEntity
{
    public string PhoneNumber { get; set; }

    public Guid ContactId { get; set; }
    public Contact Contact { get; set; }
}