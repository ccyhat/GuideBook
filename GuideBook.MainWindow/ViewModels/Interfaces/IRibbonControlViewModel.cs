using Caliburn.Micro;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GuideBook.MainWindow.ViewModels.Interfaces
{
    public interface IRibbonControlViewModel:IScreen
    {
        public void OpenFileClicked(object source, RoutedEventArgs e);
        public  void SaveFileAsClicked(object source, RoutedEventArgs e);
        public  void SaveFileClicked(object source, RoutedEventArgs e);
    }
}
