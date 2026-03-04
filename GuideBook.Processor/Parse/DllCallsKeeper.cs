using GuideBook.Helper.DLL_Call;
using GuideBook.Helper.GBXML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.Processor.Parse
{
    public class DllCallsKeeper:IDllCallsKeeper
    {
        public DllCalls DllCalls { get; private set; } = null!;
        public void SetDllCalls(DllCalls dllcalls)
        {
            this.DllCalls = dllcalls;
        }
    }
}
