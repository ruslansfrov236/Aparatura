using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class HeaderConfiguration : IEntityTypeConfiguration<Header>
    {
        public void Configure(EntityTypeBuilder<Header> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(h => h.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(h => h.Description)
                .IsRequired()
                .HasMaxLength(1000);
            builder.Property(h=> h.BackgroundImageUrl)
                .HasMaxLength(500);
            builder.Property(h => h.ImageUrl)
                .HasMaxLength(500);

            builder.Property(a => a.Content).IsRequired()
                .HasMaxLength(200);
            builder.HasMany(h => h.Buttons)
                .WithOne(b => b.Header)
                .HasForeignKey(b => b.HeaderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(h => h.Features)
                .WithOne(f => f.Header)
                .HasForeignKey(f => f.HeaderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.ToTable("Headers");
        }
    }
}
