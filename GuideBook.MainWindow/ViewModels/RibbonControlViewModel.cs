using Caliburn.Micro;
using GuideBook.Helper.Configs;
using GuideBook.Helper.DLL_Call;
using GuideBook.Helper.GBXML;
using GuideBook.Helper.Message;
using GuideBook.MainWindow.ViewModels.Interfaces;
using GuideBook.Processor.Parse.Interfaces;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace GuideBook.MainWindow.ViewModels
{
    public class RibbonControlViewModel : Screen, IRibbonControlViewModel
    {
        private readonly IParseProcessor _parseProcessor;
        private readonly IATSKeeper _atsKeeper;
        private readonly IDllCallsKeeper _dllCallsKeeper;
        private readonly IEventAggregator _eventAggregator;
        private readonly ITemplateConverter _templateConverter;

        public RibbonControlViewModel(
            IParseProcessor parseProcessor,
            IATSKeeper atsKeeper,
            IDllCallsKeeper dllCallsKeeper,
            IEventAggregator eventAggregator,
            ITemplateConverter templateConverter
            )
        {
           _parseProcessor = parseProcessor;
            _atsKeeper = atsKeeper;
            _dllCallsKeeper= dllCallsKeeper;
            _eventAggregator = eventAggregator;
            _templateConverter = templateConverter;
        }
        public async void OpenFileClicked(object source, RoutedEventArgs e)
        {
            // 获取配置实例
            var config = PathSaver.Instance.Config;
            // 使用LastFilePath或默认路径
            string initialPath = config.LastFilePath;
            if (string.IsNullOrEmpty(initialPath) || !Directory.Exists(initialPath))
            {
                // 回退到应用程序目录
                initialPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            // 打开文件对话框
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "gbxml文件 (*.gbxml) | *.gbxml";
            ofd.InitialDirectory = initialPath;
            if (ofd.ShowDialog() == true)
            {
                
                //// 更新配置中的路径
                config.LastFilePath = Path.GetDirectoryName(ofd.FileName) ?? initialPath;
                //// 保存配置
                await PathSaver.Instance.SaveConfigAsync();
                //// 处理选中的文件
                if (!string.IsNullOrEmpty(ofd.FileName))
                {
                    DllCalls dllCalls = await _parseProcessor.ParseDllCallsAsync();
                    _dllCallsKeeper.SetDllCalls(dllCalls);                  
                    ATSTemplate ats = await _parseProcessor.ParseATSAsync(ofd.FileName);
                    _atsKeeper.SetATS(ats);                  
                    await _eventAggregator.PublishOnUIThreadAsync(new RibbonControlMessage());
                }
              
            }
           
        }
        public async void SaveFileAsClicked(object source, RoutedEventArgs e)
        {
            OpenFolderDialog ofd = new OpenFolderDialog();
            ofd.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;

            if (ofd.ShowDialog() == true)
            {
                ResetIds();
                await _parseProcessor.SaveATSAsync(ofd.FolderName, _atsKeeper.ATS);
            }
           
        }
        public  void SaveFileClicked(object source, RoutedEventArgs e)
        {

        }
        public async void LoadOldTemplateClicked(object source, RoutedEventArgs e)
        {
            // 获取配置实例
            var config = PathSaver.Instance.Config;
            // 使用 LastFilePath 或默认路径
            string initialPath = config.LastFilePath;
            if (string.IsNullOrEmpty(initialPath) || !Directory.Exists(initialPath))
            {
                // 回退到应用程序目录
                initialPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            // 打开文件对话框
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "gbxml 文件 (*.gbxml) | *.gbxml";
            ofd.InitialDirectory = initialPath;
            if (ofd.ShowDialog() == true)
            {
                // 更新配置中的路径
                config.LastFilePath = Path.GetDirectoryName(ofd.FileName) ?? initialPath;
                // 保存配置
                await PathSaver.Instance.SaveConfigAsync();
                // 处理选中的文件
                if (!string.IsNullOrEmpty(ofd.FileName))
                {
                    // 调用转换服务将旧模板转换为新格式
                    ATSTemplate ats = await _templateConverter.ConvertFromLegacyAsync(ofd.FileName);
                    _atsKeeper.SetATS(ats);
                    await _eventAggregator.PublishOnUIThreadAsync(new RibbonControlMessage());
                }
            }
        }
        private void ResetIds()
        {          
            for (int i=0;i< _atsKeeper.ATS.Device.Groups.Count; i++)
            {
                _atsKeeper.ATS.Device.Groups[i].Id = $"Group_{i+1}";
                for (int j = 0; j < _atsKeeper.ATS.Device.Groups[i].TestItems.Count; j++) {
                    _atsKeeper.ATS.Device.Groups[i].TestItems[j].Id = $"TestItem_{j + 1}";
                    for (int k = 0; k < _atsKeeper.ATS.Device.Groups[i].TestItems[j].SubItems.Count; k++) {
                        _atsKeeper.ATS.Device.Groups[i].TestItems[j].SubItems[k].Id = $"SubItem_{k + 1}";
                    }
                }

            }
        }

    }
}
