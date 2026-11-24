using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.data.EntityConfiguration
{
    public sealed class StatisticConfiguration : IEntityTypeConfiguration<Statistic>
    {
        public void Configure(EntityTypeBuilder<Statistic> builder)
        {
           builder.HasKey(s => s.Id);
            builder.Property(s => s.Title).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Value).IsRequired().HasMaxLength(1000);
     
            builder.ToTable("Statistics");
        }
    }
}
