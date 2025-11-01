using DataNexus.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.Infrastructure.Plugins
{
    public class ReverseProcessor : IDataProcessor<string, string>
    {
        public string Process(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            char[] chars = input.ToCharArray();
            int i = 0;
            int j = chars.Length - 1;

            char[] result = new char[chars.Length];
            while (i < j)
            {
                char left = chars[i];
                result[i] = chars[j];
                result[j] = left;
                i++;
                j--;
            }
            return new string(result);
        }
    }
}
