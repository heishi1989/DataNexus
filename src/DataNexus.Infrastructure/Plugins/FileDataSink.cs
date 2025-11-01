using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    public class FileDataSink : IDataSink<string>
    {
        private readonly string _outputPath;

        public FileDataSink(string outputPath)
        {
            _outputPath = outputPath;
        }

        public void WritenData(IEnumerable<string> data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_outputPath)!);
            File.WriteAllLines(_outputPath, data);
            Console.WriteLine($"Data has been written to {_outputPath} successfully.");
        }
    }
}
