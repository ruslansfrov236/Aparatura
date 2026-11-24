namespace aparatura.data.EntityConfiguration;

public sealed class ContactLocationConfiguration : IEntityTypeConfiguration<ContactLocation>
{
    public void Configure(EntityTypeBuilder<ContactLocation> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Address)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.PostalCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Address)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Latitude)
            .IsRequired();

        builder.Property(a => a.Longitude)
            .IsRequired();

        builder.Property(a => a.GoogleMapsUrl)
            .HasMaxLength(500);

     
        builder.ToTable("ContactLocations");
    }
}