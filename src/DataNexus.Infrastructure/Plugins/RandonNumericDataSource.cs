using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    public class RandomNumberDataSource : IDataSource<int>
    {
        private readonly int _count;

        public RandomNumberDataSource(int count = 10) => _count = count;

        public IEnumerable<int> ReadData()
        {
            var rng = new Random();
            for (int i = 0; i < _count; i++)
            {
                yield return rng.Next(0, 100);
            }
        }
    }
}
