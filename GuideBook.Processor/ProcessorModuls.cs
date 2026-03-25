using Autofac;
using GuideBook.Processor.Moduels;
using GuideBook.Processor.Moduels.Interfaces;
using GuideBook.Processor.Parse;
using GuideBook.Processor.Parse.Interfaces;


namespace GuideBook.Processor
{
    public class ProcessorModuls:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ATSKeeper>().As<IATSKeeper>().SingleInstance();
            builder.RegisterType<DllCallsKeeper>().As<IDllCallsKeeper>().SingleInstance();
            builder.RegisterType<ParseProcessor>().As<IParseProcessor>().SingleInstance();
            builder.RegisterType<ATSTreeManager>().As<IATSTreeManager>().SingleInstance();
            builder.RegisterType<TemplateConverter>().As<ITemplateConverter>().SingleInstance();
        }
    }
}
