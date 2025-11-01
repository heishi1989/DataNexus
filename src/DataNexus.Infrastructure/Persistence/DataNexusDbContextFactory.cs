using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DataNexus.Infrastructure.Persistence;

public class DataNexusDbContextFactory : IDesignTimeDbContextFactory<DataNexusDbContext>
{
    public DataNexusDbContext CreateDbContext(string[] args)
    {
        // Fallback cho EF CLI khi không chạy qua Program.cs của WebApi/EdgeHost
        var cfg = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var cn = cfg.GetConnectionString("SqlServer")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=DataNexus.Dev;Integrated Security=true;TrustServerCertificate=True";

        var builder = new DbContextOptionsBuilder<DataNexusDbContext>();
        builder.UseSqlServer(cn, sql => sql.EnableRetryOnFailure());
        return new DataNexusDbContext(builder.Options);
    }
}
