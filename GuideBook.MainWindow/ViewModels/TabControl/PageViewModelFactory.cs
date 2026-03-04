using Caliburn.Micro;
using GuideBook.MainWindow.ViewModels.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.MainWindow.ViewModels.TabControl
{
    public class PageViewModelFactory:IPageViewModelFactory
    {


      

        // 核心：接收动态参数，创建ViewModel实例
        public AttributeTagViewModel CreateAttributePage(object aTSBinding,List<int>depth)
        {
            // 调用有参构造，传入动态参数 + 注入的服务
            return new AttributeTagViewModel(
                aTSBinding, depth      // Get阶段补充的动态参数
            );
        }
    }
}
