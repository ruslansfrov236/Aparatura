namespace aparatura.data.EntityConfiguration;

public sealed class HeaderAnimasiyConfiguration:IEntityTypeConfiguration<HeaderAnimasiya>
{
    public void Configure(EntityTypeBuilder<HeaderAnimasiya> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Title).IsRequired().HasMaxLength(100);
        builder.Property(h => h.Content).IsRequired().HasMaxLength(1000);
        builder.ToTable("HeaderAnimasiyas");
    }
}