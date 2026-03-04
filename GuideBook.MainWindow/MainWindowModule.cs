using Autofac;
using GuideBook.MainWindow.ViewModels.TabControl;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.MainWindow
{
    public class MainWindowModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {



            // 注册 View（保持原样）
            builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
                   .Where(t => t.Name.EndsWith("View"))
                   .AsSelf()
                   .InstancePerDependency();


            // 将 XMLTreeViewModel 注册为单例，保证应用中注入的是同一个实例
            builder.RegisterType<ViewModels.XMLTreeViewModel>()
                .As<ViewModels.Interfaces.IXMLTreeViewModel>()
                .AsSelf()
                .InstancePerDependency();
            builder.RegisterType<ViewModels.MainWindowViewModel>()
                .As<ViewModels.Interfaces.IMainWindowViewModel>()
                .AsSelf()
                .InstancePerDependency();
            builder.RegisterType<ViewModels.RibbonControlViewModel>()
                .As<ViewModels.Interfaces.IRibbonControlViewModel>()
                .AsSelf()
                .InstancePerDependency();
            builder.RegisterType<ViewModels.EditControlViewModel>()
                .As<ViewModels.Interfaces.IEditControlViewModel>()
                .AsSelf()
                .InstancePerDependency();
            builder.RegisterType<PageViewModelFactory>()
                .As<ViewModels.Interfaces.IPageViewModelFactory>()
                .AsSelf()
                .SingleInstance();




        }
    }
}
