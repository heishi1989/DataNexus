using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    public class ConsoleDataSink<T> : IDataSink<T>
    {
        public void WritenData(IEnumerable<T> data)
        {
            foreach (var d in data)
            {
                Console.WriteLine($"[Sink Output] {d}");
            }
        }
    }
}
