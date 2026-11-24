namespace aparatura.data.EntityConfiguration;

public sealed class ContactPhoneConfiguration: IEntityTypeConfiguration<ContactPhone>
{
    public void Configure(EntityTypeBuilder<ContactPhone> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.PhoneNumber).IsRequired().HasMaxLength(13);
        

        builder.ToTable("ContactPhones");
    }
}