using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataNexus.Domain.Interfaces;

namespace DataNexus.Infrastructure.Plugins
{
    public class CsvDataSource : BaseDataSource<string>
    {
        private readonly string _filePath;

        public CsvDataSource( string filePath)
        {
            _filePath = filePath;
        }

        public IEnumerable<string> ReadData()
        {
            if (!File.Exists(_filePath))
            {
                throw new FileNotFoundException($"CSV file not found: {_filePath}");
            }

            return File.ReadLines(_filePath);
        }

        protected override IEnumerable<string> ReadCore()
        {
            if (!File.Exists(_filePath))
            {
                throw new FileNotFoundException($"CSV file not found: {_filePath}");
            }

            return File.ReadLines(_filePath);
        }
    }
}
