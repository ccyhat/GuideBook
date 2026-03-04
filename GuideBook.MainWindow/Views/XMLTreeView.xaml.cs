using GuideBook.MainWindow.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace GuideBook.MainWindow.Views
{
    /// <summary>
    /// XMLTreeView.xaml 的交互逻辑
    /// </summary>
    public partial class XMLTreeView : UserControl
    {
        public XMLTreeView()
        {
            InitializeComponent();
        }

      
    }
    public class VisibilityConverter : IValueConverter
    {      
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isVisible)
            {
                // 获取转换器参数（区分“添加”/“删除”菜单）
                var menuType = parameter?.ToString() ?? string.Empty;

                switch (menuType)
                {
                    case "Menu":
                        return isVisible ? Visibility.Visible : Visibility.Collapsed;
                  
                    default:
                        return Visibility.Visible;
                }
                
            }
            return Visibility.Collapsed;
        }

        // 反向转换（无需实现）
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // 保留原有同级判断转换器（粘贴功能用）
    public class IsEnableConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
