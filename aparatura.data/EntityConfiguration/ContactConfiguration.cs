namespace aparatura.data.EntityConfiguration;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.HasKey(a => a.Id);

       

       

        builder.Property(a => a.WorkingHours)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(a => a.Phones)
            .WithOne(a => a.Contact)
            .HasForeignKey(a => a.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Emails)
            .WithOne(a => a.Contact)
            .HasForeignKey(a => a.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(a => a.Locations)
            .WithOne(a => a.Contact)
            .HasForeignKey(a => a.ContactId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Contacts");
    }
}