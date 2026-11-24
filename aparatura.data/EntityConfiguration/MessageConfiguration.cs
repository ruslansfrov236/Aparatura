namespace aparatura.data.EntityConfiguration;

public sealed class MessageConfiguration:IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.FullName).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Phone).IsRequired().HasMaxLength(13);
        builder.Property(a => a.Email).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Value).HasMaxLength(500);

        builder.ToTable("Messages");
    }
}