using Caliburn.Micro;
using GuideBook.Helper.GBXML;
using GuideBook.Helper.Message;
using GuideBook.MainWindow.ViewModels.Interfaces;
using GuideBook.Processor.Moduels.Interfaces;
using GuideBook.Processor.Parse.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GuideBook.MainWindow.ViewModels
{
    public class XMLTreeViewModel : Screen, IXMLTreeViewModel, IHandle<RibbonControlMessage>, IHandle<EditControlMessage>
    {
        // 保持 ObservableCollection 用于动态更新
        private ObservableCollection<TreeNodeViewModel> _treeItems = new();
        public ObservableCollection<TreeNodeViewModel> ATSTree {
            get => _treeItems;
            set=>Set(ref _treeItems, value);
        }
     
        private readonly IATSKeeper _aTSKeeper;
        private readonly IEventAggregator _eventAggregator;
        public XMLTreeViewModel(
            IATSKeeper aTSKeeper,
            IEventAggregator eventAggregator
            )
        {
            _aTSKeeper = aTSKeeper;
            _eventAggregator = eventAggregator;
            _eventAggregator.SubscribeOnUIThread(this);
        }

        /// <summary>
        /// 重新加载ATSTemplate数据并构建多级树形结构
        /// 层级结构：
        /// devType（总节点）
        /// └─ Device.Name（设备名称节点）
        ///    └─ Group（分组节点）
        ///       └─ TestItem（测试项节点）
        ///          └─ SubItem（子测试项节点）
        /// </summary>
        public  void BuildTreeFromATS()
        {
           
                // 1. 清空原有树形节点，避免数据叠加
                ATSTree.Clear();
                // 2. 创建树形总节点：显示ATSTemplate的devType属性值
                var rootNode = new TreeNodeViewModel($"{_aTSKeeper.ATS.DevType}");
                ATSTree.Add(rootNode); // 先添加根节点到集合

                // 3. 创建设备名称节点：显示Device.Name（为空时显示"未设置"）
                var deviceNameNode = new TreeNodeViewModel($"{_aTSKeeper.ATS.Device?.Name ?? "未设置"}");
                rootNode.AddChild(deviceNameNode);

                // 4. 遍历设备下的所有分组（Groups）：为空时使用空集合避免空引用
                foreach (var group in _aTSKeeper.ATS.Device?.Groups ?? Enumerable.Empty<Group>())
                {
                    // 4.1 创建分组节点：显示分组名称
                    var groupNode = deviceNameNode.AddChildWithBinding(group.Name, group);
                    // 5. 遍历当前分组下的所有测试项（TestItems）
                    foreach (var testitem in group.TestItems)
                    {
                        // 5.1 创建测试项节点：显示测试项名称
                        var testNode = groupNode.AddChildWithBinding(testitem.Name, testitem);
                        // 6. 遍历当前测试项下的所有子测试项（SubItems）
                        foreach (var subitem in testitem.SubItems)
                        {
                            // 6.1 创建子测试项节点：显示子测试项名称
                            testNode.AddChildWithBinding(subitem.Name, subitem);
                        }
                    }
                }
            
        }
        public void ChangeNodeName(string name, List<int> depth)
        {
            var nodes=ATSTree.First().Children;
            for (int i = 0; i < depth.Count; i++) {
                if(i== depth.Count - 1)
                {
                    nodes[depth[i]].Name = name;
                }
                else
                {
                    nodes = nodes[depth[i]].Children;
                }                
            }        
        }
        public Task HandleAsync(RibbonControlMessage message, CancellationToken cancellationToken)
        {
            BuildTreeFromATS();
            return Task.CompletedTask;
        }
        public Task HandleAsync(EditControlMessage message, CancellationToken cancellationToken)
        {
            ChangeNodeName(message.Name, message.Depth);
            return Task.CompletedTask;
        }

    }
   

}

