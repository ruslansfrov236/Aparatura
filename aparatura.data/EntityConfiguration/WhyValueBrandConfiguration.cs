namespace aparatura.data.EntityConfiguration;

public class WhyValueBrandConfiguration:IEntityTypeConfiguration<WhyValueBrand>
{
    public void Configure(EntityTypeBuilder<WhyValueBrand> builder)
    {

        builder.HasKey(a => a.Id);
        builder.Property(a => a.BrandId).IsRequired();
        builder.Property(a => a.WhyValueId).IsRequired();


        builder.ToTable("WhyValueBrand");
    }
}