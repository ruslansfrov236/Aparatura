namespace aparatura.data.EntityConfiguration;

public sealed class ProductViewConfiguration : IEntityTypeConfiguration<ProductView>
{
    public void Configure(EntityTypeBuilder<ProductView> builder)
    {
        builder.ToTable("ProductViews");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ProductId);
        builder.HasIndex(x => x.SessionId);

        builder.Property(x => x.SessionId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ViewedAt)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductViews)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}