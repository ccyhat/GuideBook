using Caliburn.Micro;
using GuideBook.Helper.GBXML;
using GuideBook.MainWindow.ViewModels.Interfaces;
using GuideBook.Processor.Parse;
using System.Windows;
using System.Windows.Threading;


namespace GuideBook.MainWindow.ViewModels
{
    public class MainWindowViewModel : Conductor<object>, IMainWindowViewModel
    {
     
        // 暴露给 XAML 绑定的属性
        public IRibbonControlViewModel RibbonControlViewModel { get; }
        public IEditControlViewModel EditControlViewModel { get; }
        public IXMLTreeViewModel XMLTreeViewModel { get; }
       
        public MainWindowViewModel(
            IRibbonControlViewModel ribbonControlViewModel,
            IEditControlViewModel editControlViewModel,
            IXMLTreeViewModel xMLTreeViewModel
        )
        {
            RibbonControlViewModel = ribbonControlViewModel;
            EditControlViewModel = editControlViewModel;
            XMLTreeViewModel = xMLTreeViewModel;
        }
        

    }
}
