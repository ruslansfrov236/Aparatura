using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class ProductSubCategoryConfiguration : IEntityTypeConfiguration<ProductSubCategory>
    {
        public void Configure(EntityTypeBuilder<ProductSubCategory> builder)
        {
            builder.HasIndex(ps => ps.Id);
            builder.HasOne(p => p.SubCategory).WithMany(p => p.ProductSubCategories).HasForeignKey(p => p.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Product).WithMany(p => p.ProductSubCategories).HasForeignKey(p => p.ProductId).OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("ProductSubCategories");
        }
    }
}
