using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.MainWindow.ViewModels
{
    public class TabItemViewModel : PropertyChangedBase
    {
        private string _header = string.Empty;

        // Tab标题（对应原Header属性）
        public string Header
        {
            get => _header;
            set => Set(ref _header, value);
        }
        private object _content = null!;
        // Tab内容（可以是任意控件/文本/自定义对象）
        public object Content
        {
            get => _content;
            set => Set(ref _content, value);
        }


    }
}
