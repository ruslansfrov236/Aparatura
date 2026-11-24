namespace aparatura.entity.Dto;

public sealed record CreateContactDto( 
    string WorkingHours, List<string> phone, List<string> email, string Adress, string City ,
    string PostalCode ,double Latitude,  double Longitude, string? GoogleMapsUrl , string country );

public sealed record UpdateContactDto(string id ,  string WorkingHours, List<string> phone, List<string> email, string Adress, string City ,
    string PostalCode ,double Latitude,  double Longitude, string? GoogleMapsUrl , string country  );

public sealed record ContactDto(
    string id,
    string WorkingHours,
    List<ContactPhone> phone,
    List<ContactEmail> email,
    string Adress,
    string City,
    string PostalCode,
    double Latitude,
    double Longitude,
    string? GoogleMapsUrl,
    string country,
    bool isDeleted);





