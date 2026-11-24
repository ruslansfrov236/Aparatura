namespace aparatura.data.EntityConfiguration;

public class WhyValueConfiguration:IEntityTypeConfiguration<WhyValue>
{
    public void Configure(EntityTypeBuilder<WhyValue> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Value).IsRequired().HasMaxLength(200);

        builder.Property(a => a.Name).IsRequired().HasMaxLength(200);

        builder.HasMany(a => a.WhyValueBrand).WithOne(a => a.WhyValue)
            .HasForeignKey(a => a.WhyValueId)
            .OnDelete(DeleteBehavior.Cascade);
       

        builder.ToTable("WhyValue");
    }
}