using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class BrandConfiguration : IEntityTypeConfiguration<Brands>
    {
        public void Configure(EntityTypeBuilder<Brands> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
          
            builder.Property(b => b.ImageUrl).HasMaxLength(200);
            builder.HasMany(a => a.WhyValueBrands)
                .WithOne(a => a.Brand)
                .HasForeignKey(a => a.BrandId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.ToTable("Brands");
        }
    }
}
