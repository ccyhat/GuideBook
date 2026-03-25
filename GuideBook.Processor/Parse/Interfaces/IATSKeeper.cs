using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuideBook.Helper.GBXML;

namespace GuideBook.Processor.Parse.Interfaces
{
    public interface IATSKeeper
    {
        ATSTemplate ATS { get; }
        void SetATS(ATSTemplate ats);
    }
}
