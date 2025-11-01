using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    internal class ApiDataSource : BaseDataSource<string>
    {
        private readonly string _url;
        private readonly HttpClient _client = new();

        public ApiDataSource(string url) => _url = url;

        public IEnumerable<string> ReadData()
        {
            var json = _client.GetStringAsync(_url).Result;
            return [json];
        }

        protected override IEnumerable<string> ReadCore()
        {
            var json = _client.GetStringAsync(_url).Result;
            return [json];
        }
    }
}
