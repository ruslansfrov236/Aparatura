namespace aparatura.data.EntityConfiguration;

public class ContactEmailConfiguration:IEntityTypeConfiguration<ContactEmail>
{
    public void Configure(EntityTypeBuilder<ContactEmail> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Email).IsRequired().HasMaxLength(200);
        

        builder.ToTable("ContactEmails");
    }
}