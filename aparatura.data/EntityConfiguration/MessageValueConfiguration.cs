namespace aparatura.data.EntityConfiguration;

public sealed class MessageValueConfiguration:IEntityTypeConfiguration<MessageValue>
{
    public void Configure(EntityTypeBuilder<MessageValue> builder)
    {
        builder.Property(x => x.FullNameTitle)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.EmailTitle)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.PhoneTitle)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.MessageTitle)
            .IsRequired()
            .HasMaxLength(100);
    }
}