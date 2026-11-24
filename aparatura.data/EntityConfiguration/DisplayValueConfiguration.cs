namespace aparatura.data.EntityConfiguration;

public sealed class DisplayValueConfiguration:IEntityTypeConfiguration<DisplayValue>
{
    public void Configure(EntityTypeBuilder<DisplayValue> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Value).IsRequired().HasMaxLength(200);
        builder.Property(a => a.DisplayValueType).HasConversion<byte>().IsRequired().IsUnicode();
        
        builder.ToTable("DisplayValue");
    }
}