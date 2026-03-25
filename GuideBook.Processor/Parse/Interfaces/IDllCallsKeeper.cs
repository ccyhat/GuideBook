using GuideBook.Helper.DLL_Call;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.Processor.Parse.Interfaces
{
    public interface IDllCallsKeeper
    {
        public DllCalls DllCalls { get; } 
        public void SetDllCalls(DllCalls dllcalls);
    }
}
