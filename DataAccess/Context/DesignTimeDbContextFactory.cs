using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccess.Context
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OnlineEduContext>
    {
        public OnlineEduContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<OnlineEduContext>();
            
            // Bağlantı dizesi, burada manuel olarak yazılmalı
            optionsBuilder.UseSqlServer("server=localhost;user=SA;password=reallyStrongPwd123;database=OnlineEdu;TrustServerCertificate=true;Integrated Security=false;");

            return new OnlineEduContext(optionsBuilder.Options);
        }
    }
}