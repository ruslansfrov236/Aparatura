using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class AboutConfiguration : IEntityTypeConfiguration<About>
    {
        public void Configure(EntityTypeBuilder<About> builder)
        {
            builder.HasKey(a => a.Id);  
            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(a => a.Content)
                .IsRequired()
                .HasMaxLength(1000);
            builder.Property(a => a.Description)
                .IsRequired()
                .HasMaxLength(1000);
            builder.Property(a => a.ImageUrl)
                .HasMaxLength(200);

            builder.ToTable("Abouts");
        }
    }
}
