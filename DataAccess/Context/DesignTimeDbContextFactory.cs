using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccess.Context
{
    /// <summary>Used by the "dotnet ef" commands only.</summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OnlineEduContext>
    {
        public OnlineEduContext CreateDbContext(string[] args)
        {
            // Same name as in appsettings.json, so one environment variable covers both.
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? @"Server=(localdb)\MSSQLLocalDB;Database=OnlineEdu;Trusted_Connection=True;TrustServerCertificate=True;";

            var optionsBuilder = new DbContextOptionsBuilder<OnlineEduContext>();
            optionsBuilder.UseSqlServer(connectionString);
            return new OnlineEduContext(optionsBuilder.Options);
        }
    }
}
