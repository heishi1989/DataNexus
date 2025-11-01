using DataNexus.Shared.Lockups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.EdgeHost.UI.Delegates
{
    public class CodeNameSelected
    {
        public delegate void CodeNameSelectedHandler(CodeNameDto selected);
    }
}
