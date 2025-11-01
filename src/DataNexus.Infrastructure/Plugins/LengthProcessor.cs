using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    internal class LengthProcessor : IDataProcessor<string, int>
    {
        public int Process(string input) => input.Length;
    }
}
