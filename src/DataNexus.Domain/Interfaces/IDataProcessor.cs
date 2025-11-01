using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Domain.Interfaces
{
    /// <summary>
    /// Xu ly doc du lieu tu nguon
    /// </summary>
    /// <typeparam name="TIn"></typeparam>
    /// <typeparam name="TOut"></typeparam>
    public interface IDataProcessor<TIn, TOut>
    {
        TOut Process(TIn input);
    }
}
