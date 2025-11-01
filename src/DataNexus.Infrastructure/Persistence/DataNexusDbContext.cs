using DataNexus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DataNexus.Infrastructure.Persistence;

public class DataNexusDbContext : DbContext
{
    public DataNexusDbContext(DbContextOptions<DataNexusDbContext> options) : base(options) { }

    public DbSet<Device> Devices => Set<Device>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<UserAccount> Users => Set<UserAccount>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Device>(e =>
        {
            e.ToTable("Devices");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.DeviceCode).IsUnique();
            e.Property(x => x.DeviceCode).HasMaxLength(64).IsRequired();
            e.Property(x => x.DeviceName).HasMaxLength(256).IsRequired();
        });
        
        b.Entity<PluginDescriptor>(e =>
        {
            e.ToTable("PluginDescriptors");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Code).HasMaxLength(64).IsRequired();
            e.Property(x => x.Name).HasMaxLength(256).IsRequired();
        });

        b.Entity<UserAccount>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).IsRequired().HasMaxLength(64);
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.Roles).HasMaxLength(256);
        });

        b.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.TokenHash }).IsUnique();
            e.Property(x => x.TokenHash).IsRequired().HasMaxLength(88); // Base64 của SHA256 = 44 ký tự; để dư
            e.Property(x => x.Device).HasMaxLength(128);
            e.Property(x => x.IpAddress).HasMaxLength(64);
        });
    }
}
