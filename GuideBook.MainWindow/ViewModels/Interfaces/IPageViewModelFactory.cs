using GuideBook.MainWindow.ViewModels.TabControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.MainWindow.ViewModels.Interfaces
{
    public interface IPageViewModelFactory
    {
        //先这样，后期再改造为更通用的工厂类
        public AttributeTagViewModel CreateAttributePage(object aTSBinding, List<int> depth);
    }
}
