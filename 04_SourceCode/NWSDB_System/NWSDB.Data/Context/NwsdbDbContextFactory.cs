using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NWSDB.Data.Context
{
    public class NwsdbDbContextFactory : IDesignTimeDbContextFactory<NwsdbDbContext>
    {
        public NwsdbDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<NwsdbDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=NWSDB_System;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new NwsdbDbContext(optionsBuilder.Options);
        }
    }
}