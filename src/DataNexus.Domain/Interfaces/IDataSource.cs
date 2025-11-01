using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Domain.Interfaces
{
    /// <summary>
    /// Dai dien cho nguon du lieu(sensor, API, file, etc.)
    /// </summary>
    public interface IDataSource<T>
    {
        IEnumerable<T> ReadData();
    }
}
