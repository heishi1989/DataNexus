using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    public class UpperCaseProcessor : IDataProcessor<string, string>
    {
        public string Process(string input) => input.ToUpperInvariant();
    }
}
