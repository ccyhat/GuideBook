using Caliburn.Micro;
using GuideBook.Helper.GBXML;
using GuideBook.Helper.Message;
using GuideBook.MainWindow.ViewModels.Interfaces;
using GuideBook.MainWindow.ViewModels.TabControl;
using GuideBook.MainWindow.Views.TabControl;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Threading;

namespace GuideBook.MainWindow.ViewModels
{
    public class EditControlViewModel: Screen, IEditControlViewModel,IHandle<XMLTreeMessage>
    {
        #region View绑定内容
        public ObservableCollection<TabItemViewModel> TabItems { get; set; }= new ();

        private TabItemViewModel _selectedTabItem =null!;
        public TabItemViewModel SelectedTabItem
        {
            get => _selectedTabItem;
            set=>Set(ref _selectedTabItem, value);           
        }
        #endregion
        private readonly IEventAggregator _eventAggregator;
        public EditControlViewModel(
            IEventAggregator eventAggregator

        )
        {

            TabItems.Add(new TabItemViewModel
            {
                Header = "开始",
                Content = new HomeViewModel()

            });
         
            SelectedTabItem = TabItems.FirstOrDefault() ?? new TabItemViewModel();           
            _eventAggregator = eventAggregator;
            _eventAggregator.SubscribeOnUIThread(this);
        }
        
        public async Task HandleAsync(XMLTreeMessage message, CancellationToken cancellationToken)
        {

            // 置空选中项，解除绑定引用
            SelectedTabItem = null;
            // 等待 UI 线程处理完所有挂起操作
            await Application.Current.Dispatcher.InvokeAsync(
                () => { },
                DispatcherPriority.ContextIdle
             );

            // 此时再清空集合，不会有绑定残留
            TabItems.Clear();

            await BuildTagProcess(message);
        }
        private async Task BuildTagProcess(XMLTreeMessage message) {
            var aTSBinding=message.GetATSBinding();
            if (aTSBinding != null) {
                switch (aTSBinding) { 
                    case Group group:
                        await BuildGroupTag(group,message.Depth);
                        break;
                    case TestItem testitem:
                        await BuildTestItemTag(testitem, message.Depth);
                        break;
                    case SubItem subitem:
                        await BuildSubItemTag(subitem, message.Depth);
                        break;
                    default:
                        throw new NotSupportedException($"不支持的ATSBinding类型：{aTSBinding.GetType().FullName}，仅支持Group/TestItem/SubItem类型");
                }
            }
        }
        private  Task BuildGroupTag(Group group, List<int> depth)
        {
            var fac = IoC.Get<PageViewModelFactory>();
   
            TabItems.Add(new TabItemViewModel
            {
                Header = "属性",
                
                Content = fac.CreateAttributePage(group, depth)
            });
            SelectedTabItem = TabItems.FirstOrDefault() ?? new TabItemViewModel();
            return Task.CompletedTask;
        }
        private Task BuildTestItemTag(TestItem testItem, List<int> depth)
        {
            var fac = IoC.Get<PageViewModelFactory>();

            TabItems.Add(new TabItemViewModel
            {
                Header = "属性",

                Content = fac.CreateAttributePage(testItem, depth)
            });
            SelectedTabItem = TabItems.FirstOrDefault() ?? new TabItemViewModel();
            return Task.CompletedTask;
        }
        private Task BuildSubItemTag(SubItem subItem, List<int> depth)
        {
            var fac = IoC.Get<PageViewModelFactory>();

            TabItems.Add(new TabItemViewModel
            {
                Header = "属性",

                Content = fac.CreateAttributePage(subItem, depth)
            });
            SelectedTabItem = TabItems.FirstOrDefault() ?? new TabItemViewModel();
            return Task.CompletedTask;
        }
    }
   
}
