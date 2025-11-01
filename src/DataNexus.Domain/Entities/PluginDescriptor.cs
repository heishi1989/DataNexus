using System;

namespace DataNexus.Domain.Entities
{
    /// <summary>
    /// Đại diện cho thông tin mô tả (metadata) của một Plugin/Driver
    /// được nạp vào hệ thống DataNexus tại runtime.
    /// Lưu trong database để quản lý version, tình trạng, và audit log.
    /// </summary>
    public class PluginDescriptor
    {
        /// <summary>
        /// Khóa định danh duy nhất (GUID)
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Mã định danh plugin (ví dụ: Driver.ModbusTcp)
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Tên hiển thị thân thiện (ví dụ: "Modbus TCP Driver")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Phiên bản plugin (được đọc từ assembly)
        /// </summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// Tên assembly đã nạp (ví dụ: Driver.ModbusTcp.dll)
        /// </summary>
        public string AssemblyName { get; set; } = string.Empty;

        /// <summary>
        /// Đường dẫn file vật lý (nếu là plugin runtime)
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả ngắn gọn về chức năng plugin
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Loại plugin (ví dụ: "Driver", "Processor", "Sink", "Source")
        /// </summary>
        public string Type { get; set; } = "Driver";

        /// <summary>
        /// Cờ kích hoạt (plugin có được phép load không)
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// Thời điểm plugin được phát hiện và nạp lần đầu
        /// </summary>
        public DateTimeOffset RegisteredAt { get; set; } = DateTimeOffset.Now;

        /// <summary>
        /// Lần cuối cùng plugin được cập nhật / nạp lại
        /// </summary>
        public DateTimeOffset? LastReloadedAt { get; set; }

        /// <summary>
        /// Tên người hoặc service đã đăng ký plugin (Audit)
        /// </summary>
        public string? RegisteredBy { get; set; }

        /// <summary>
        /// Ghi chú nội bộ hoặc log chi tiết
        /// </summary>
        public string? Notes { get; set; }
    }
}
