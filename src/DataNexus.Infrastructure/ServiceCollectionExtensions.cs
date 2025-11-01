using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DataNexus.Infrastructure.Persistence;
using DataNexus.Domain.Interfaces.Repositories;
using DataNexus.Infrastructure.Persistence.Repositories;

namespace DataNexus.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // Kết nối SQL Server
            services.AddDbContext<DataNexusDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("Default")));

            // Đăng ký repository hoặc unit of work (nếu có)
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

            return services;
        }
    }
}
