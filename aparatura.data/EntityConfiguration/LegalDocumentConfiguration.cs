using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class LegalDocumentConfiguration : IEntityTypeConfiguration<LegalDocument>
    {
        public void Configure(EntityTypeBuilder<LegalDocument> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Title).IsRequired().HasMaxLength(100);
            builder.Property(l => l.Content).IsRequired().HasMaxLength(int.MaxValue);
            builder.Property(l => l.LegalDocumentType).HasConversion<byte>().IsRequired().IsUnicode();
            builder.ToTable("LegalDocuments");
        }
    }
}
