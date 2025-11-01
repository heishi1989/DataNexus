using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataNexus.Domain.Entities;

namespace DataNexus.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Repository interface cho thực thể Device.
    /// Chịu trách nhiệm truy xuất, lưu trữ và cập nhật dữ liệu thiết bị.
    /// </summary>
    public interface IDeviceRepository
    {
        /// <summary>
        /// Lấy tất cả thiết bị đang hoạt động.
        /// </summary>
        Task<IEnumerable<Device>> GetAllAsync();

        /// <summary>
        /// Tìm thiết bị theo ID.
        /// </summary>
        Task<Device?> GetByIdAsync(Guid id);

        /// <summary>
        /// Tìm thiết bị theo mã định danh (DeviceCode).
        /// </summary>
        Task<Device?> GetByCodeAsync(string deviceCode);

        /// <summary>
        /// Thêm mới thiết bị.
        /// </summary>
        Task AddAsync(Device device);

        /// <summary>
        /// Cập nhật thông tin thiết bị.
        /// </summary>
        Task UpdateAsync(Device device);

        /// <summary>
        /// Xóa thiết bị (mềm hoặc cứng tùy cấu hình).
        /// </summary>
        Task DeleteAsync(Guid id);
    }
}
