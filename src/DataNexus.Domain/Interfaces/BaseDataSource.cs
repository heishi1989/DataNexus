using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Domain.Interfaces
{
    /// <summary>
    /// Lop truu tuong co so cho cac nguon du lieu (CSV, API, MQTT,...)
    /// Chua logic chung: Mo ta, logging, thong ke lan doc cuoi
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BaseDataSource<T> : IDataSource<T>
    {
        public string SourceName { get; protected set; } = "UnnamedSource";
        public DateTimeOffset LastReadTime { get; protected set; }

        // Su kien de cac lop con co the phat log
        public event Action<string>? OnLog;

        public IEnumerable<T> ReadData()
        {
            try 
            {
                OnLog?.Invoke($"[{SourceName}] Bắt đầu đọc dữ liệu...");
                var data = ReadCore();
                LastReadTime = DateTimeOffset.Now;
                OnLog?.Invoke($"[{SourceName}] Đọc thành công lúc {LastReadTime:HH:mm:ss}");
                return data;
            }
            catch (Exception ex) 
            {
                OnLog?.Invoke($"[{SourceName}] Lỗi khi đọc dữ liệu: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Phuong thuc truu tuong bat buoc cac lop con trien khai
        /// </summary>
        /// <returns></returns>
        protected abstract IEnumerable<T> ReadCore();
    }
}
