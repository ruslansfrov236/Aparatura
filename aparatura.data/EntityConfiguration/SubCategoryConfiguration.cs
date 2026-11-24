using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class SubCategoryConfiguration : IEntityTypeConfiguration<SubCategory>
    {
        public void Configure(EntityTypeBuilder<SubCategory> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.CategoryId).IsRequired();
            builder.HasOne(x => x.Category)
                   .WithMany(c => c.SubCategories)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);
         
          
            builder.HasIndex(x => new { x.Name, x.CategoryId }).IsUnique();

            builder.ToTable("SubCategories");
        }
    }
}
