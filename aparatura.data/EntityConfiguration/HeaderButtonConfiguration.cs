using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class HeaderButtonConfiguration : IEntityTypeConfiguration<HeaderButton>
    {
        public void Configure(EntityTypeBuilder<HeaderButton> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(h => h.Title).IsRequired().HasMaxLength(100);
            builder.Property(h => h.Url).IsRequired().HasMaxLength(200);
            builder.Property(h => h.IconUrl).IsRequired().HasMaxLength(1000);
            builder.ToTable("HeaderButtons");
        }
    }
}
