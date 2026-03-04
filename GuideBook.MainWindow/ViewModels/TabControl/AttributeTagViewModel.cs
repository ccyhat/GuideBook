using Caliburn.Micro;
using GuideBook.Helper.GBXML;
using GuideBook.Helper.Message;
using GuideBook.MainWindow.ViewModels.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GuideBook.MainWindow.ViewModels.TabControl
{
    public class AttributeTagViewModel: Screen,IAttributeTagViewModel
    {
        #region View绑定内容
        public string Name {
            get => GetValue(new TypeMapper<string>().AddGetter<Helper.GBXML.Group>(g => g.Name)
                .AddGetter<TestItem>(t => t.Name)
                .AddGetter<SubItem>(t => t.Name), string.Empty);
            set => SetValue(new TypeMapper<string>().AddSetter<Helper.GBXML.Group>(SetGroupName)
                .AddSetter<TestItem>(SetTestItemName)
                .AddSetter<SubItem>(SetSubItemName), value);
        }
        public bool IsEnable
        {
            get => GetValue(new TypeMapper<bool>().AddGetter<Helper.GBXML.Group>(g => g.Enable == "1")
                .AddGetter<TestItem>(t => t.Enable == "1")
                .AddGetter<SubItem>(t => true), false);
            set => SetValue(new TypeMapper<bool>().AddSetter<Helper.GBXML.Group>(SetGroupEnable)
                .AddSetter<TestItem>(SetTestItemEnable)
                .AddSetter<SubItem>(SetSubItemEnable), value);
        }
        public bool IsShow
        {
            get => GetValue(new TypeMapper<bool>().AddGetter<Helper.GBXML.Group>(g => g.Show == "1")
                .AddGetter<TestItem>(t => t.Enable == "1")
                .AddGetter<SubItem>(t => true), false);
            set => SetValue(new TypeMapper<bool>().AddSetter<Helper.GBXML.Group>(SetGroupShow)
                .AddSetter<TestItem>(SetTestItemShow)
                .AddSetter<SubItem>(SetSubItemShow), value);     
        }
        public SubItemAttributeTagViewModel SubItemAttributeTagViewModel { get; set; } = null!;
        #endregion
        public object ATSBinding { get; }
        private readonly IEventAggregator _eventAggregator;
        private List<int> _depth;
        public AttributeTagViewModel(object aTSBinding,List<int>depth)
        {
            ATSBinding = aTSBinding;                    
            this._depth = depth;
            if (_depth.Count == 4)
            {
                SubItemAttributeTagViewModel = new SubItemAttributeTagViewModel(ATSBinding);
            }
            _eventAggregator = IoC.Get<IEventAggregator>();
        }
        private bool SetGroupShow(Helper.GBXML.Group group, bool isShow)
        {
            string newValue = isShow ? "1" : "0";
            if (group.Show != newValue)
            {
                group.Show = newValue;
                return true;
            }
            return false;
        }
        private bool SetGroupEnable(Helper.GBXML.Group group, bool isEnable)
        {
            string newValue = isEnable ? "1" : "0";
            if (group.Enable != newValue)
            {
                group.Enable = newValue;
                return true;
            }
            return false;
        }
        private  bool  SetGroupName(Helper.GBXML.Group group, string newName)
        {
            if (group.Name != newName)
            {
                group.Name = newName;
                _eventAggregator.PublishOnUIThreadAsync(new EditControlMessage(Name, _depth));
                return true;
            }
            return false;
        }
        private bool SetTestItemShow(TestItem testItem, bool isShow)
        {
            string newValue = isShow ? "1" : "0";
            if (testItem.Show != newValue)
            {
                testItem.Show = newValue;
                return true;
            }
            return false;
        }
        private bool SetTestItemEnable(TestItem testItem, bool isEnable)
        {
            string newValue = isEnable ? "1" : "0";
            if (testItem.Enable != newValue)
            {
                testItem.Enable = newValue;
                return true;
            }
            return false;
        }
        private bool SetTestItemName(TestItem testItem, string newName)
        {
            if (testItem.Name != newName)
            {
                testItem.Name = newName;
                _eventAggregator.PublishOnUIThreadAsync(new EditControlMessage(Name, _depth));
                return true;
            }
            return false;
        }
        private bool SetSubItemShow(SubItem subItem, bool isShow)
        {
            //string newValue = isShow ? "1" : "0";
            //if (testItem.Show != newValue)
            //{
            //    testItem.Show = newValue;
            //    return true;
            //}
            return false;
        }
        private bool SetSubItemEnable(SubItem subItem, bool isEnable)
        {
            //string newValue = isEnable ? "1" : "0";
            //if (testItem.Enable != newValue)
            //{
            //    testItem.Enable = newValue;
            //    return true;
            //}
            return false;
        }
        private bool SetSubItemName(SubItem subItem, string newName)
        {
            if (subItem.Name != newName)
            {
                subItem.Name = newName;
                _eventAggregator.PublishOnUIThreadAsync(new EditControlMessage(Name, _depth));
                return true;
            }
            return false;
        }
        private TResult GetValue<TResult>(TypeMapper<TResult> mapper, TResult defaultValue = default!)
        {
            var getter = mapper.GetGetter(ATSBinding);
            return getter != null ? getter(ATSBinding) : defaultValue;
        }
        private void SetValue<T>(TypeMapper<T> mapper, T value, [CallerMemberName] string? propertyName = null)
        {
            var setter = mapper.GetSetter(ATSBinding);
            if (setter != null)
            {
                bool isUpdated = setter(ATSBinding, value);
                if (isUpdated)
                {
                    NotifyOfPropertyChange(propertyName);
                }
            }
        }

    }
    public class TypeMapper<T>
    {
        private readonly Dictionary<Type, Func<object, T, bool>> _setters = new();
        private readonly Dictionary<Type, Func<object, T>> _getters = new();

        public TypeMapper<T> AddGetter<TSource>(Func<TSource, T> getter) where TSource : class
        {
            _getters[typeof(TSource)] = obj => getter(obj as TSource);
            return this;
        }

        public TypeMapper<T> AddSetter<TSource>(Func<TSource, T, bool> setter) where TSource : class
        {
            _setters[typeof(TSource)] = (obj, v) =>
            {
                var source = obj as TSource;
                return source != null ? setter(source, v) : false;
            };
            return this;
        }

        public Func<object, T>? GetGetter(object obj) =>
            obj != null && _getters.TryGetValue(obj.GetType(), out var getter) ? getter : null;

        public Func<object, T, bool>? GetSetter(object obj) =>
            obj != null && _setters.TryGetValue(obj.GetType(), out var setter) ? setter : null;
    }

}
