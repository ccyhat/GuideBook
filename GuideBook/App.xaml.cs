using System.Configuration;
using System.Data;
using System.Text;
using System.Windows;

namespace GuideBook
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private AutofacBootstrapper _bootstrapper { get; set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            // 初始化 Caliburn + Autofac 启动器（核心）
            _bootstrapper = new AutofacBootstrapper();
            //注册GB2312编码
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            // 调用基类（不要省略）
            base.OnStartup(e);
        }

       
    }

}
