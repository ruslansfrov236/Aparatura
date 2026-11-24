namespace aparatura.entity.Entity;

public sealed class ContactLocation : BaseEntity
{
   
  
    public string Country { get; set; }
   
   
    public string City { get; set; }
    public string PostalCode { get; set; }
    public string Address { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string? GoogleMapsUrl { get; set; }

    public Guid ContactId { get; set; }
    public Contact Contact { get; set; }
}