namespace aparatura.data.EntityConfiguration;

public sealed class WhyChooseConfiguration:IEntityTypeConfiguration<WhyChoose>
{
    public void Configure(EntityTypeBuilder<WhyChoose> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Title).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Content).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Voice).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Description).IsRequired().HasMaxLength(500);
     
        builder.ToTable("WhyChooses");
    }
}