using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataNexus.Domain.Entities;
using DataNexus.Domain.Interfaces.Repositories;

namespace DataNexus.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Triển khai repository cho Device sử dụng Entity Framework Core.
    /// Thực hiện các thao tác CRUD trên bảng Devices trong DataNexusDbContext.
    /// </summary>
    internal class DeviceRepository : IDeviceRepository
    {
        private readonly DataNexusDbContext _dbContext;

        public DeviceRepository(DataNexusDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Device>> GetAllAsync()
        {
            return await _dbContext.Devices
                .OrderBy(d => d.DeviceCode)
                .ToListAsync();
        }

        public async Task<Device?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Devices
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Device?> GetByCodeAsync(string deviceCode)
        {
            return await _dbContext.Devices
                .FirstOrDefaultAsync(d => d.DeviceCode == deviceCode);
        }

        public async Task AddAsync(Device device)
        {
            _dbContext.Devices.Add(device);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Device device)
        {
            _dbContext.Devices.Update(device);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbContext.Devices.FindAsync(id);
            if (entity != null)
            {
                _dbContext.Devices.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
