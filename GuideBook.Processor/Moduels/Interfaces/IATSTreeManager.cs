using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.Processor.Moduels.Interfaces
{
    public interface IATSTreeManager
    {
        public Task DeleteNode(List<int> depth);
        public Task CopyNode(List<int> depth);
        public Task PasteNode(List<int> depth);
        public Task<object> GetInstanceCopyValueAsync();
    }
}
