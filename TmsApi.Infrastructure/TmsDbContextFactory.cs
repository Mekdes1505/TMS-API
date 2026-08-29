using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TmsApi.Infrastructure.Persistence; // or your namespace for TmsDbContext

namespace TmsApi.Infrastructure
{
    public class TmsDbContextFactory : IDesignTimeDbContextFactory<TmsDbContext>
    {
        public TmsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TmsDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=TmsDb;Username=postgres;Password=1234");

            return new TmsDbContext(optionsBuilder.Options);
        }
    }
}
