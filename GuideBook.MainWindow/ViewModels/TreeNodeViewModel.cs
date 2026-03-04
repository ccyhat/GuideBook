using Caliburn.Micro;
using GuideBook.Helper.GBXML;
using GuideBook.Helper.Message;
using GuideBook.MainWindow.ViewModels.Interfaces;
using GuideBook.MainWindow.Views;
using GuideBook.Processor.Moduels.Interfaces;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GuideBook.MainWindow.ViewModels
{
    // 节点类保持不变，已实现属性变更通知
    public class TreeNodeViewModel : PropertyChangedBase
    {
        #region View中绑定的变量
        private bool _isEnable = false;
        public bool IsEnable
        {
            get => _isEnable;
            set => Set(ref _isEnable, value);
        }
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);

        }

        private bool _canPaste = false;
        public bool CanPaste
        {
            get => _canPaste;
            set => Set(ref _canPaste, value);
        }

        private bool _isSelected = false;
        public bool IsSelected
        {
            get => _isSelected;
            set => Set(ref _isSelected, value);
        }
        // 子节点集合用 ObservableCollection，支持动态增删
        private ObservableCollection<TreeNodeViewModel> _children = new();
        public ObservableCollection<TreeNodeViewModel> Children
        {
            get => _children;
            set => Set(ref _children, value);
        }
        #endregion
        private static List<int> _pastedepth = new();
        private static TreeNodeViewModel _lastClickedNode = null!;
        private object _aTSBingding { get; set; } = null!;
        enum Mode
        {
            COPY,
            CUT
        }
        static private KeyValuePair<Mode, TreeNodeViewModel> _copyNode = new KeyValuePair<Mode, TreeNodeViewModel>();

        private TreeNodeViewModel _parent = null!;
        public TreeNodeViewModel Parent
        {
            get => _parent;
            private set // 私有化set，只允许通过AddChild/RemoveChild修改
            {
                _parent = value;
            }
        }

        public TreeNodeViewModel(string name)
        {
            Name = name;
        }
        /// <summary>
        /// 核心方法：添加子节点（自动设置父节点）
        /// 替代直接操作Children.Add，确保父子关系正确
        /// </summary>
        /// <param name="childNode">要添加的子节点</param>
        public void AddChild(TreeNodeViewModel childNode)
        {
            if (childNode == null) return;

            // 先移除子节点原有父节点的引用（避免重复挂载）
            childNode.Parent?.Children.Remove(childNode);

            // 设置父子关系
            childNode.Parent = this;
            Children.Add(childNode);
        }

        public TreeNodeViewModel AddChildWithBinding(string childName, object bindingValue)
        {
            var childNode = new TreeNodeViewModel(childName);

            // 先移除子节点原有父节点的引用
            childNode.Parent?.Children.Remove(childNode);

            // 设置父子关系
            childNode.Parent = this;
            Children.Add(childNode);

            // 绑定数据
            childNode._aTSBingding = bindingValue;

            return childNode;
        }
        private List<int> GetNodeDepth(TreeNodeViewModel currentNode)
        {
            var depth = new List<int>();
            GetNodeDepthRecursively(currentNode, depth);
            return depth;
        }
        private TreeNodeViewModel GetRootNode(TreeNodeViewModel currentNode)
        {
            GetRootNode(currentNode.Parent);
            if (currentNode.Parent == null)
            {
                return currentNode;
            }
            return null!;
        }


        /// <summary>
        /// 递归获取节点的深度索引
        /// </summary>
        /// <param name="t">要获取深度的节点</param>
        /// <param name="depth">存储深度索引的列表</param>
        /// <param name="isFirstCall">是否是第一次调用递归方法</param>
        private void GetNodeDepthRecursively(TreeNodeViewModel currentNode, List<int> depth, bool isFirstCall = true)
        {
            // 仅首次调用时清空列表（递归调用时传false，避免重复清空）
            if (isFirstCall)
            {
                depth.Clear();
            }

            // 递归核心逻辑：向上查找父节点，记录索引
            if (currentNode.Parent != null)
            {

                depth.Insert(0, currentNode.Parent.Children.IndexOf(currentNode));
                // 递归调用时传false，避免清空列表
                GetNodeDepthRecursively(currentNode.Parent, depth, false);
            }

            return;
        }
        /// <summary>
        /// 深拷贝当前节点（包括所有子节点，自动维护父子关系）
        /// </summary>
        /// <param name="newParent">拷贝后的节点的父节点（可选，默认null）</param>
        /// <returns>与原节点完全独立的深拷贝对象</returns>
        public TreeNodeViewModel DeepClone(TreeNodeViewModel newParent = null)
        {
            // 1. 拷贝当前节点的基础属性（值类型/字符串）
            var clone = new TreeNodeViewModel(this.Name)
            {
                CanPaste = false,
                IsSelected = false,
                _aTSBingding = IoC.Get<IATSTreeManager>().GetInstanceCopyValueAsync(),
                Parent = newParent
            };

            // 2. 递归拷贝所有子节点（核心：深拷贝必须处理嵌套集合）
            foreach (var child in this.Children)
            {
                // 子节点的深拷贝，同时设置其父节点为当前拷贝节点
                var childClone = child.DeepClone(clone);
                clone.Children.Add(childClone);
            }
            return clone;
        }

        #region View中绑定的方法
        public async void DeleteNode(TreeNodeViewModel CurrentNode)
        {
            var aTSTreeManager = IoC.Get<IATSTreeManager>();
            var depth = GetNodeDepth(CurrentNode);
            await aTSTreeManager.DeleteNode(depth);
            Parent.Children.Remove(this);

        }
        public async void CopyNode(TreeNodeViewModel CurrentNode)
        {
            var depth = GetNodeDepth(CurrentNode);
            _pastedepth = depth;
            await IoC.Get<IATSTreeManager>().CopyNode(depth);
            _copyNode = new KeyValuePair<Mode, TreeNodeViewModel>(Mode.COPY, CurrentNode);
        }
        public async void PasteNode(TreeNodeViewModel CurrentNode)
        {
            var depth = GetNodeDepth(CurrentNode);
            await IoC.Get<IATSTreeManager>().PasteNode(depth);
            int insertNum = CurrentNode.Parent.Children.IndexOf(CurrentNode) + 1;
            if (_copyNode.Key == Mode.COPY)
            {
                CurrentNode.Parent.Children.Insert(insertNum, _copyNode.Value.DeepClone(CurrentNode.Parent));
            }
            else
            {
                CurrentNode.Parent.Children.Insert(insertNum, _copyNode.Value.DeepClone(CurrentNode.Parent));
                var nodes = _copyNode.Value.Parent.Children;
                nodes.Remove(_copyNode.Value);
            }

        }
        public async void CutNode(TreeNodeViewModel CurrentNode)
        {
            var depth = GetNodeDepth(CurrentNode);
            _pastedepth = depth;
            await IoC.Get<IATSTreeManager>().CopyNode(depth);
            _copyNode = new KeyValuePair<Mode, TreeNodeViewModel>(Mode.CUT, CurrentNode);
        }

        public async void OnRightClick(MouseButtonEventArgs e, TreeViewItem source)
        {
            IsSelected = true;
            var depth = GetNodeDepth(this);
            if (_pastedepth.Count == depth.Count && _copyNode.Value != null)
            {
                CanPaste = true;
            }
            else
            {
                CanPaste = false;
            }
            IsEnable = depth.Count > 1 ? true : false;
            e.Handled = true;
        }
        public async void OnLeftClick(MouseButtonEventArgs e, TreeViewItem source)
        {
            var depth= GetNodeDepth(this);
            if (_lastClickedNode != null)
            {
                if (this == _lastClickedNode|| depth.Count < 2)
                {
                    // 两次点击同一节点或深度小于2，不发布消息，直接返回
                    return;
                }
            }
            else
            {
                if (depth.Count < 2)
                {
                    return ;
                }
            }

            // 消息
            var eventAggregator = IoC.Get<IEventAggregator>();

            await eventAggregator.PublishOnUIThreadAsync(new XMLTreeMessage(this._aTSBingding, depth));

            // 更新上一次点击的节点记录
            _lastClickedNode = this;

        }
        #endregion
    }


}


