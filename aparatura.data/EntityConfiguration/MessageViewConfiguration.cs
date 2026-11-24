namespace aparatura.data.EntityConfiguration;

public class MessageViewConfiguration:IEntityTypeConfiguration<MessageView>
{
    public void Configure(EntityTypeBuilder<MessageView> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.IsRead).HasConversion<byte>().HasMaxLength(2);
        builder.Property(a => a.IsReplied).HasConversion<byte>().HasMaxLength(2);
        builder.Property(a => a.ReadAt);
        builder.Property(a => a.RepliedAt);

        builder.HasOne(a => a.Message).WithMany(a => a.MessageViews).HasForeignKey(a => a.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(a => a.User).WithMany(a => a.MessageViews).HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.ToTable("MessageView");
    }
}