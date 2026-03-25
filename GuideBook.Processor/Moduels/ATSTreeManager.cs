using GuideBook.Processor.Moduels.Interfaces;
using GuideBook.Helper.GBXML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuideBook.Processor.Parse.Interfaces;

namespace GuideBook.Processor.Moduels
{
    public class ATSTreeManager: IATSTreeManager
    {
        private readonly IATSKeeper _aTSKeeper;
        private static object _copyNode=new object();
        public ATSTreeManager(
            IATSKeeper aTSKeeper
            ) 
        { 
            _aTSKeeper = aTSKeeper;
        }
        public Task DeleteNode(List<int>depth)
        {
            var ats = _aTSKeeper.ATS;
            if (depth.Count == 2)
            {
                ats.Device.Groups.RemoveAt(depth[1]);
            }
            if(depth.Count == 3)
            {
                ats.Device.Groups[depth[1]].TestItems.RemoveAt(depth[2]);
            }
            if (depth.Count == 4)
            {
                ats.Device.Groups[depth[1]].TestItems[depth[2]].SubItems.RemoveAt(depth[3]);
            }
            return Task.CompletedTask;
         
        }
        public Task CopyNode(List<int> depth)
        {
            var ats = _aTSKeeper.ATS;
            if (depth.Count == 2)
            {
                _copyNode = ats.Device.Groups[depth[1]].Clone();
            }
            if (depth.Count == 3)
            {
                _copyNode = ats.Device.Groups[depth[1]].TestItems[depth[2]].Clone();
            }
            if (depth.Count == 4)
            {
                _copyNode = ats.Device.Groups[depth[1]].TestItems[depth[2]].SubItems[depth[3]].Clone();
            }
            return Task.CompletedTask;
        }
        public Task PasteNode(List<int> depth)
        {
            var ats = _aTSKeeper.ATS;
            if(depth.Count == 2)
            {
                ats.Device.Groups.Insert(depth[1], (Group)_copyNode);
            }
            if (depth.Count == 3)
            {
                ats.Device.Groups[depth[1]].TestItems.Insert(depth[2], (TestItem)_copyNode);
            }
            if (depth.Count == 4)
            {
                ats.Device.Groups[depth[1]].TestItems[depth[2]].SubItems.Insert(depth[3], (SubItem)_copyNode);
            }
            return Task.CompletedTask;

        }
        public Task<object> GetInstanceCopyValueAsync()
        {
            return Task.FromResult(_copyNode);
        }
    }
}
