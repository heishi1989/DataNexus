using System;
using System.Threading;
using System.Threading.Tasks;

namespace DataNexus.Application.Pipeline
{
    /// <summary>
    /// Hợp đồng chung cho một pipeline xử lý dữ liệu.
    /// </summary>
    /// <typeparam name="TIn">Kiểu dữ liệu đầu vào</typeparam>
    /// <typeparam name="TOut">Kiểu dữ liệu đầu ra</typeparam>
    public interface IPipeline<TIn, TOut>
    {
        /// <summary>
        /// Sự kiện dùng để log hoặc debug trong quá trình pipeline chạy.
        /// </summary>
        event Action<string>? OnLog;

        /// <summary>
        /// Thực thi pipeline: đọc dữ liệu từ nguồn, xử lý, ghi kết quả.
        /// </summary>
        void Execute();

        /// <summary>
        /// thực thi pipeline bất đồng bộ với hỗ trợ hủy bỏ.
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task ExecuteAsync(CancellationToken ct = default); 
    }
}
