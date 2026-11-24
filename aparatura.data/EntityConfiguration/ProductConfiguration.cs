using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
          builder.HasKey(p=> p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Description).HasMaxLength(500);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.Property(p => p.Days).IsRequired();
            builder.Property(p => p.Ceo).HasMaxLength(100);
            builder.Property(p => p.ImageUrl).HasMaxLength(200);
           
           builder.ToTable("Products");
        }
    }
}
