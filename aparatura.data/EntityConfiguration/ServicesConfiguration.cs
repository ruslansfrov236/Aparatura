namespace aparatura.data.EntityConfiguration;

public class ServicesConfiguration:IEntityTypeConfiguration<Services>
{
    public void Configure(EntityTypeBuilder<Services> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
        builder.Property(x => x.IconUrl).HasMaxLength(1000);
        builder.Property(x => x.Description).HasMaxLength(500);
      
      builder.ToTable("Services");
    }
}