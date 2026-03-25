using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuideBook.Helper.DLL_Call;
using GuideBook.Helper.GBXML;

namespace GuideBook.Processor.Parse.Interfaces
{
    public interface IParseProcessor
    {
        public Task<ATSTemplate> ParseATSAsync(string xmlFilePath);
        public Task<DllCalls> ParseDllCallsAsync();
        public Task SaveATSAsync(string path, ATSTemplate ats);
    }
}
