using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class SocialConfiguration : IEntityTypeConfiguration<Social>
    {
        public void Configure(EntityTypeBuilder<Social> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
            builder.Property(s => s.IconUrl).HasMaxLength(200); 
            builder.Property(s => s.Link).IsRequired().HasMaxLength(200);
            builder.ToTable("Social");
        }
    }
}
