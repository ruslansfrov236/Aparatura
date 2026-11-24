namespace aparatura.entity.Entity;

public sealed class Contact : BaseEntity
{
    public string WorkingHours { get; set; }

    public ICollection<ContactPhone> Phones { get; set; }
        = new List<ContactPhone>();

    public ICollection<ContactEmail> Emails { get; set; }
        = new List<ContactEmail>();

    public ICollection<ContactLocation> Locations { get; set; }
        = new List<ContactLocation>();
}