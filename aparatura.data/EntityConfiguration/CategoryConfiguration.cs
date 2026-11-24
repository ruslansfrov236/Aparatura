namespace aparatura.data.EntityConfiguration
{
    public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
           builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.İconUrl).HasMaxLength(1000);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.Count).IsRequired();
            builder.HasMany(x => x.SubCategories)
               .WithOne(x => x.Category)
               .HasForeignKey(x => x.CategoryId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Products).WithOne(p => p.Category).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Cascade);
            builder.ToTable("Categories");
        }
    }
}
