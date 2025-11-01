using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Domain.Interfaces
{
    /// <summary>
    /// Dich den cua du lieu sau khi xu ly
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDataSink<T>
    {
        void WritenData(IEnumerable<T> data);
    }
}
