
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuideBook.Helper.GBXML;

namespace GuideBook.Processor.Parse
{
    public class ATSKeeper : IATSKeeper
    {
        public ATSTemplate ATS { get; private set; } = null!;
        public void SetATS(ATSTemplate ats)
        {
            this.ATS = ats;
        }
    }
}
