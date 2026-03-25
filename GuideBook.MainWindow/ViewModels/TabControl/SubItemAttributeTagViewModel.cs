using Autofac.Core;
using Caliburn.Micro;
using GuideBook.Helper.DLL_Call;
using GuideBook.Helper.GBXML;
using GuideBook.Helper.Message;
using GuideBook.Processor.Parse.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Threading;

namespace GuideBook.MainWindow.ViewModels.TabControl
{
    public class SubItemAttributeTagViewModel:Screen,IHandle<DLLParamsMessage>
    {
        #region View绑定内容
        private ObservableCollection<DLLParams> _parameters=new();
        public ObservableCollection<DLLParams> Parameters 
        {
            get => _parameters;
            set => Set(ref _parameters,value);
        }
        private DLLParams _selectedParameter = null!;
        public DLLParams SelectedParameter
        {
            get => _selectedParameter;
            set => Set(ref _selectedParameter, value);
        }
        private ObservableCollection<string> _typeOptions = new();
        /// <summary>
        /// Type下拉框的选项列表
        /// </summary>
        public ObservableCollection<string> TypeOptions
        {
            get => _typeOptions;
            set => Set(ref _typeOptions, value); // Set方法自动触发PropertyChanged事件
        }

        private int _selectedType = 0;
        /// <summary>
        /// Type下拉框选中的项
        /// </summary>
        public int SelectedType
        {
            get => _selectedType;
            set => Set(ref _selectedType, value);
        }

        private ObservableCollection<string> _dllOptions=new();
        public ObservableCollection<string> DllOptions
        {
            get => _dllOptions;
            set => Set(ref _dllOptions, value);
        }

        private int _selectedDll =0;
        public int SelectedDll
        {
            get => _selectedDll;
            set
            { 
                if(Set(ref _selectedDll, value)&& _selectedDll>=0)
                {
                    var funclist = dllcalls.DllCallList[value].FuncList;
                    _subItem.ModuleId = dllcalls.DllCallList[value].Id;
                    UpdateFuncComboBox(funclist, 0);
                }
            }
        }

        private ObservableCollection<string> _functionOptions=new();
        public ObservableCollection<string> FunctionOptions
        {
            get => _functionOptions;
            set => Set(ref _functionOptions, value);
        }

        private int _selectedFunction =0;
        public int SelectedFunction
        {
            get => _selectedFunction;
            set { 
                if(Set(ref _selectedFunction, value)&& _selectedFunction>=0)
                {
                   
                        var valuelist = dllcalls.DllCallList[SelectedDll].FuncList[SelectedFunction].Paras.ValueList;
                        _subItem.FuncID = dllcalls.DllCallList[SelectedDll].FuncList[SelectedFunction].Id;
                        UpdateParamDataGrid(valuelist);
                    

                }
            } 
        }
        private string _scriptInit = string.Empty;
        public string ScriptInit
        {
            get => _scriptInit;
            set
            {
               if(Set(ref _scriptInit, value))
               {
                    _subItem.ScriptInit.CData=value;
               }
            }
        }

        private string _scriptResult = string.Empty;
        public string ScriptResult
        {
            get => _scriptResult;
            set
            {
                if(Set(ref _scriptResult, value))
                {
                    _subItem.ScriptResult.CData = value;
                }
            }
        }

        #endregion
        private SubItem _subItem=null!;
        private readonly IEventAggregator _eventAggregator;
        private DllCalls dllcalls;
        public SubItemAttributeTagViewModel(object aTSBinding)
        {
            if (aTSBinding != null)
            {
                _subItem = aTSBinding as SubItem ?? new SubItem();

              
            }
            _eventAggregator = IoC.Get<IEventAggregator>();
            dllcalls = IoC.Get<IDllCallsKeeper>().DllCalls;
            Init();
            _eventAggregator.SubscribeOnUIThread(this);
        }

        private void Init()
        {
            TypeOptions.Add("DllCall");
            SelectedType = 0;
            var dll_index = dllcalls.DllCallList.FindIndex(D => D.Id == _subItem.ModuleId);
            if(dll_index != -1 ) 
            {
                var dll = dllcalls.DllCallList[dll_index];
                UpdateDllComboBox(dllcalls.DllCallList, dll_index, false);
               
                var func_index= dll.FuncList.FindIndex(F=>F.Id==_subItem.FuncID);
                if (func_index != -1) {
                    var func = dll.FuncList[func_index];
                    UpdateFuncComboBox(dll.FuncList, func_index,false);
                    if (!Parameters.All(para => func.Paras.ValueList.Any(V => V.Id == para.Name))){
                        UpdateParamDataGrid(func.Paras.ValueList);
                    }
                    else
                    {                      
                        UpdateParamDataGrid(func.Paras.ValueList, _subItem.Parameters.CData);
                    }
                }
                else
                {
                    UpdateFuncComboBox(dll.FuncList, 0);
                }

            }
            else
            {
                UpdateDllComboBox(dllcalls.DllCallList, 0);
            }
            ScriptInit = _subItem.ScriptInit.CData;
            ScriptResult = _subItem.ScriptResult.CData;
        }
        private void UpdateTypeComboBox()
        {
            TypeOptions.Clear();
            TypeOptions.Add("DllCall");
            SelectedType = 0;
            UpdateDllComboBox(dllcalls.DllCallList, 0);
        }
        private void UpdateDllComboBox(List<DllCall> dllCalls,int index,bool isUpdateNext=true)
        {
            DllOptions.Clear();
            foreach (var dllCall in dllCalls) {
                DllOptions.Add(dllCall.Id);
            }
            
            SelectedDll = index;
            
            if (isUpdateNext)
            {
                UpdateFuncComboBox(dllCalls[index].FuncList, 0);
            }
            
        }
        private void UpdateFuncComboBox(List<Func> funcs,int index, bool isUpdateNext = true)
        {
            FunctionOptions.Clear();
            foreach (var func in funcs) { 
                FunctionOptions.Add(func.Id);
            }
      
            SelectedFunction = index;
            if (isUpdateNext)
            {
                UpdateParamDataGrid(funcs[index].Paras.ValueList);
            }
           
        }
        private void UpdateParamDataGrid(List<Value> values,string Cdata="")
        {
            Parameters.Clear();
            if (Cdata == string.Empty)
            {
               
                foreach (var value in values)
                {
                    Parameters.Add(new DLLParams(value.Id, ""));
                }
            }
            else
            {

                var parameters = Cdata.TrimEnd(';').Split(';');
                foreach (var param in parameters)
                {
                    var pair = param.Split("=");
                    Parameters.Add(new DLLParams(pair.FirstOrDefault(), pair.LastOrDefault()));
                }
            }
            
        }
        
        private void UpdateSubItemCData()
        {
            if (_subItem == null) return;

            // 拼接CData：格式为 "name1=value1;name2=value2;..."
            var cDataBuilder = new StringBuilder();
            foreach (var param in Parameters)
            {
                // 排除空名称的参数（可选，根据业务需求）
                if (string.IsNullOrWhiteSpace(param.Name)) continue;
                cDataBuilder.Append($"{param.Name}={param.Value};");
            }
            // 更新原始SubItem的CData
            _subItem.Parameters.CData = cDataBuilder.ToString().TrimEnd(';');
            // 同步更新其他属性


        }
        public Task HandleAsync(DLLParamsMessage message, CancellationToken cancellationToken)
        {
            UpdateSubItemCData();
            return Task.CompletedTask;
        }

    }
    public class DLLParams : Screen
    {       
        #region View绑定内容

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                if (Set(ref _name, value))
                {
                    _eventAggregator.PublishOnUIThreadAsync(new DLLParamsMessage());
                }
            }
        }
        private string _value = string.Empty;
        public string Value
        {
            get => _value;
            set
            {
                if (Set(ref _value, value))
                {
                    _eventAggregator.PublishOnUIThreadAsync(new DLLParamsMessage());
                }
            }
        }
        #endregion
        private readonly IEventAggregator _eventAggregator;
        public DLLParams(string paramName,string paramValue)
        {
            _eventAggregator = IoC.Get<IEventAggregator>();
            Name =paramName;
            Value=paramValue;
           
        }
    
        
    }
}
