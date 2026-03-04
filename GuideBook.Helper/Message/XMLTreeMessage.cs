using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.Helper.Message
{
    public class XMLTreeMessage
    {
        object _aTSBinding;
        List<int> _depth=new List<int>();
        public List<int> Depth {  get { return _depth; } }

        public XMLTreeMessage(object aTSBinding,List<int> depth)
        {
            _aTSBinding= aTSBinding;
            _depth = depth;
        }
        public object GetATSBinding()
        {
            return _aTSBinding;
        }
       
    }
}
