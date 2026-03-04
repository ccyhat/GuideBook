using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.Helper.Message
{
    
    public class EditControlMessage
    {
        string _name { get; set; } = string.Empty;
        List<int> _depth=new List<int>();
        public EditControlMessage(string name,List<int>depth)
        {
            _name = name;
            _depth = depth;
        }
        public string Name { get { return _name; } }
        public List<int> Depth { get { return _depth; } }
    }
}
