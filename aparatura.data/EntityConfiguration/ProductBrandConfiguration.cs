namespace aparatura.data.EntityConfiguration
{
    public sealed class ProductBrandConfiguration : IEntityTypeConfiguration<ProductBrand>
    {
        public void Configure(EntityTypeBuilder<ProductBrand> builder)
        {
            builder.HasIndex(ps => ps.Id);
            builder.HasOne(p => p.Brand).WithMany(p=>p.ProductBrands).HasForeignKey(p=>p.BrandId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(p => p.Product).WithMany(p=>p.ProductBrands).HasForeignKey(p=>p.ProductId).OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("ProductBrands");
        }
    }
}
