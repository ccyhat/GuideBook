using Caliburn.Micro;
using GuideBook.Helper.GBXML;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GuideBook.MainWindow.ViewModels.Interfaces
{
    public interface IXMLTreeViewModel:IScreen
    {
        public void BuildTreeFromATS();

    }
}
