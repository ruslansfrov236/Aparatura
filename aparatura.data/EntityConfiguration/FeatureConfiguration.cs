using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class FeatureConfiguration : IEntityTypeConfiguration<Feature>
    {
        public void Configure(EntityTypeBuilder<Feature> builder)
        {
            builder.HasKey(f => f.Id);
            builder.Property(f => f.IconUrl).HasMaxLength(200);
            builder.Property(f => f.Title).IsRequired().HasMaxLength(100);
         

            builder.ToTable("Features");
        }
    }
}
