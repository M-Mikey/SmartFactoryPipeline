

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MachineData.Data
{
    public class AppDbContext:DbContext
    {
       
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }
    
            public DbSet<MachineInputs> MachineInputs { get; set; }

        public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
        {
            public AppDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                    ?? throw new InvalidOperationException(
                        "Environment variable 'ConnectionStrings__DefaultConnection' is not set. " +
                        "Set it to your Oracle connection string before running EF Core design-time commands, e.g. " +
                        "$env:ConnectionStrings__DefaultConnection = \"User Id=...;Password=...;Data Source=localhost:1521/orclpdb\"");
                optionsBuilder.UseOracle(connectionString);

                return new AppDbContext(optionsBuilder.Options);
            }
        }
    }
}
