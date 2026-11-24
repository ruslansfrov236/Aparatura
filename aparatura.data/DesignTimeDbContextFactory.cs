using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Design;

namespace aparatura.data
{
    public sealed class DesignTimeDbContextFactory:IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
          DbContextOptionsBuilder<ApplicationDbContext> optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
          optionsBuilder.UseSqlServer(Configuration.SqlConnectionString);
          return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
