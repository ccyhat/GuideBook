using GuideBook.Helper.Configs;
using GuideBook.Helper.DLL_Call;
using GuideBook.Helper.GBXML;
using GuideBook.Processor.Parse.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GuideBook.Processor.Parse
{
    public class ParseProcessor : IParseProcessor
    {
        public Task<ATSTemplate> ParseATSAsync(string gbxmlPath)
        {
            ATSTemplate ats = XMLHelper.Deserialize<ATSTemplate>(gbxmlPath);
            ats.Name = System.IO.Path.GetFileNameWithoutExtension(gbxmlPath);
            return Task.FromResult<ATSTemplate>(ats);
        }
        public Task<DllCalls> ParseDllCallsAsync()
        {
            // 确定配置文件的保存位置（当前用户的应用数据目录）
            string exeDirectory = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
                ?? AppDomain.CurrentDomain.BaseDirectory;
            // 配置文件将保存在exe同级目录或指定子目录
            var DllCallFilePath = System.IO.Path.Combine(exeDirectory, "Config\\DLLCallConfig.xml");
            if (System.IO.Path.Exists(DllCallFilePath))
            {
                DllCalls dllCalls = XMLHelper.DeserializeFromXmlFile<DllCalls>(DllCallFilePath);
                return Task.FromResult<DllCalls>(dllCalls);
            }
            return Task.FromResult<DllCalls>(null);
        
        }
        public Task SaveATSAsync(string FolderPath, ATSTemplate ats)
        {
            string path= System.IO.Path.Combine(FolderPath, $"{ats.Name}.gbxml");
            XMLHelper.Serialize<ATSTemplate>(path,ats);
        
            return Task.CompletedTask;
        }
    }
}
