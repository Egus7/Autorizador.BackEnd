using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AutorizacionSri.Infrastructure.Data
{
    public class AutSriDbContextFactory : IDesignTimeDbContextFactory<AutSriDbContext>
    {
        public AutSriDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "AutorizacionSri.Api");

            IConfigurationRoot configuration = new ConfigurationBuilder()
               .SetBasePath(basePath).AddJsonFile("appsettings.json").Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AutSriDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new AutSriDbContext(optionsBuilder.Options);
        }
    }
}
