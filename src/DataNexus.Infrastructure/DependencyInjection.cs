using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataNexus.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration config)
    {
        foreach (var kv in config.AsEnumerable(makePathsRelative: false))
        {
            // kv.Value có thể null nếu là node trung gian (section)
            Console.WriteLine($"{kv.Key} = {kv.Value}");
        }

        var cn = config.GetConnectionString("DataNexus")
                 ?? throw new InvalidOperationException("Missing connection string 'DataNexus'");

        services.AddDbContext<Persistence.DataNexusDbContext>(opt =>
        {
            opt.UseSqlServer(cn, sql =>
            {
                sql.MigrationsAssembly(typeof(Persistence.DataNexusDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            });
        });

        return services;
    }
}
