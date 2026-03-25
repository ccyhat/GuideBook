using System.Collections.Generic;
using System.Xml.Serialization;

namespace GuideBook.Helper.OLDGBXML
{
    /// <summary>
    /// 旧模板根节点模型
    /// </summary>
    [XmlRoot("guidebook")]
    public class LegacyGuideBook
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("test-type-file")]
        public string TestTypeFile { get; set; } = string.Empty;

        [XmlAttribute("macro-file")]
        public string MacroFile { get; set; } = string.Empty;

        [XmlAttribute("device-id")]
        public string DeviceId { get; set; } = string.Empty;

        [XmlAttribute("dev-by")]
        public string DevBy { get; set; } = string.Empty;

        [XmlAttribute("version")]
        public string Version { get; set; } = string.Empty;

        [XmlAttribute("comm-cmd-config")]
        public string CommCmdConfig { get; set; } = string.Empty;

        [XmlAttribute("pp-template")]
        public string PpTemplate { get; set; } = string.Empty;

        [XmlAttribute("script-library")]
        public string ScriptLibrary { get; set; } = string.Empty;

        [XmlAttribute("ppengine-progid")]
        public string PpEngineProgId { get; set; } = string.Empty;

        [XmlAttribute("dvm-file")]
        public string DvmFile { get; set; } = string.Empty;

        [XmlAttribute("stand-file")]
        public string StandFile { get; set; } = string.Empty;

        [XmlAttribute("device-model-file")]
        public string DeviceModelFile { get; set; } = string.Empty;

        [XmlAttribute("test-control-mode")]
        public string TestControlMode { get; set; } = string.Empty;

        [XmlAttribute("expand-config-file")]
        public string ExpandConfigFile { get; set; } = string.Empty;

        [XmlAttribute("iecfg-file")]
        public string IecfgFile { get; set; } = string.Empty;

        [XmlAttribute("read-only")]
        public string ReadOnly { get; set; } = string.Empty;

        [XmlAttribute("save-rpt-to-db")]
        public string SaveRptToDb { get; set; } = string.Empty;

        [XmlElement("dataset")]
        public List<LegacyDataSet> Datasets { get; set; } = new();

        [XmlElement("job-guide")]
        public LegacyJobGuide JobGuide { get; set; } = new();

        [XmlElement("expr-script-mngr")]
        public LegacyExprScriptMngr ExprScriptMngr { get; set; } = new();

        [XmlElement("scriptmngr")]
        public LegacyScriptMngr ScriptMngr { get; set; } = new();

        [XmlElement("script-init")]
        public LegacyScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-name")]
        public LegacyScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public LegacyScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public LegacyRptMap RptMap { get; set; } = new();

        [XmlElement("device")]
        public LegacyDevice Device { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 dataset 节点
    /// </summary>
    public class LegacyDataSet
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("write-mode")]
        public string WriteMode { get; set; } = string.Empty;

        [XmlAttribute("index")]
        public string Index { get; set; } = string.Empty;

        [XmlElement("data")]
        public List<LegacyData> DataList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 dataset 下的 data 子节点
    /// </summary>
    public class LegacyData
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;

        [XmlAttribute("unit")]
        public string Unit { get; set; } = string.Empty;

        [XmlAttribute("min")]
        public string Min { get; set; } = string.Empty;

        [XmlAttribute("max")]
        public string Max { get; set; } = string.Empty;

        [XmlAttribute("format")]
        public string Format { get; set; } = string.Empty;

        [XmlAttribute("index")]
        public string Index { get; set; } = string.Empty;

        [XmlAttribute("time")]
        public string Time { get; set; } = string.Empty;

        [XmlAttribute("change")]
        public string Change { get; set; } = string.Empty;

        [XmlAttribute("step")]
        public string Step { get; set; } = string.Empty;

        [XmlElement("value")]
        public List<LegacyDataValue> ValueList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 data 下的 value 子节点
    /// </summary>
    public class LegacyDataValue
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 job-guide 节点
    /// </summary>
    public class LegacyJobGuide
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("script-init")]
        public LegacyScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-name")]
        public LegacyScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public LegacyScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public LegacyRptMap RptMap { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 script-init 节点（CDATA 内容）
    /// </summary>
    public class LegacyScriptInit
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

        [XmlText]
        public string CDataContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 script-name 节点
    /// </summary>
    public class LegacyScriptName
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

        [XmlText]
        public string CDataContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 script-result 节点
    /// </summary>
    public class LegacyScriptResult
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

        [XmlText]
        public string CDataContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 rpt-map 节点
    /// </summary>
    public class LegacyRptMap
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("data")]
        public List<LegacyRptMapData> DataList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 rpt-map 下的 data 子节点
    /// </summary>
    public class LegacyRptMapData
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("precision")]
        public string Precision { get; set; } = string.Empty;

        [XmlElement("bkmk")]
        public List<LegacyRptMapBkmk> BkmkList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 rpt-map data 下的 bkmk 子节点
    /// </summary>
    public class LegacyRptMapBkmk
    {
        [XmlAttribute("attr-id")]
        public string AttrId { get; set; } = string.Empty;

        [XmlAttribute("process")]
        public string Process { get; set; } = string.Empty;

        [XmlAttribute("fill-mode")]
        public string FillMode { get; set; } = string.Empty;

        [XmlText]
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 expr-script-mngr 节点
    /// </summary>
    public class LegacyExprScriptMngr
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 scriptmngr 节点
    /// </summary>
    public class LegacyScriptMngr
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 device 节点
    /// </summary>
    public class LegacyDevice
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("factory")]
        public string Factory { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("is-time-sets-unit-s")]
        public string IsTimeSetsUnitS { get; set; } = string.Empty;

        [XmlAttribute("src-device-model-file")]
        public string SrcDeviceModelFile { get; set; } = string.Empty;

        [XmlAttribute("dsv-text-with-value")]
        public string DsvTextWithValue { get; set; } = string.Empty;

        [XmlAttribute("dsv-text-with-utctime")]
        public string DsvTextWithUtcTime { get; set; } = string.Empty;

        [XmlElement("device-model")]
        public LegacyDeviceModel DeviceModel { get; set; } = new();

        [XmlElement("TestParameters")]
        public LegacyTestParameters TestParameters { get; set; } = new();

        [XmlElement("script-init")]
        public LegacyScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-name")]
        public LegacyScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public LegacyScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public LegacyRptMap RptMap { get; set; } = new();

        [XmlElement("items")]
        public List<LegacyItems> Items { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 device-model 节点
    /// </summary>
    public class LegacyDeviceModel
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("ppengine-progid")]
        public string PpEngineProgId { get; set; } = string.Empty;

        [XmlAttribute("pp-template")]
        public string PpTemplate { get; set; } = string.Empty;

        [XmlAttribute("device-model-file")]
        public string DeviceModelFile { get; set; } = string.Empty;

        [XmlElement("ldevice")]
        public List<LegacyLDevice> LDevices { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 ldevice 节点
    /// </summary>
    public class LegacyLDevice
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("index")]
        public string Index { get; set; } = string.Empty;

        [XmlElement("dataset")]
        public List<LegacyDeviceDataSet> DataSets { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 ldevice 下的 dataset 节点
    /// </summary>
    public class LegacyDeviceDataSet
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("rw-attr")]
        public string RwAttr { get; set; } = string.Empty;

        [XmlElement("data")]
        public List<LegacyDeviceData> DataList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 device dataset 下的 data 子节点
    /// </summary>
    public class LegacyDeviceData
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("unit")]
        public string Unit { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;

        [XmlAttribute("default-value")]
        public string DefaultValue { get; set; } = string.Empty;

        [XmlAttribute("min")]
        public string Min { get; set; } = string.Empty;

        [XmlAttribute("max")]
        public string Max { get; set; } = string.Empty;

        [XmlAttribute("data-index")]
        public string DataIndex { get; set; } = string.Empty;

        [XmlAttribute("step")]
        public string Step { get; set; } = string.Empty;

        [XmlElement("value")]
        public List<LegacyDeviceDataValue> ValueList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 device data 下的 value 子节点
    /// </summary>
    public class LegacyDeviceDataValue
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 TestParameters 节点
    /// </summary>
    public class LegacyTestParameters
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("parameter")]
        public List<LegacyTestParameter> ParameterList { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 TestParameters 下的 parameter 子节点
    /// </summary>
    public class LegacyTestParameter
    {
        [XmlAttribute("ID")]
        public string ID { get; set; } = string.Empty;

        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("detail")]
        public string Detail { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("unit")]
        public string Unit { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;

        [XmlAttribute("min")]
        public string Min { get; set; } = string.Empty;

        [XmlAttribute("max")]
        public string Max { get; set; } = string.Empty;

        [XmlAttribute("data-index")]
        public string DataIndex { get; set; } = string.Empty;

        [XmlAttribute("step")]
        public string Step { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 items 节点（测试项组，可嵌套）
    /// </summary>
    public class LegacyItems
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("tkid")]
        public string Tkid { get; set; } = string.Empty;

        [XmlAttribute("show")]
        public string Show { get; set; } = string.Empty;

        [XmlAttribute("enable")]
        public string Enable { get; set; } = string.Empty;

        [XmlAttribute("exectype")]
        public string Exectype { get; set; } = string.Empty;

        [XmlAttribute("batch-item")]
        public string BatchItem { get; set; } = string.Empty;

        [XmlAttribute("mdv-test-each")]
        public string MdvTestEach { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("characteristic-id")]
        public string CharacteristicId { get; set; } = string.Empty;

        [XmlAttribute("stxml")]
        public string Stxml { get; set; } = string.Empty;

        [XmlAttribute("wzd-map")]
        public string WzdMap { get; set; } = string.Empty;

        [XmlElement("expr-script")]
        public LegacyExprScript ExprScript { get; set; } = new();

        [XmlElement("commcmd")]
        public List<LegacyCommCmd> CommCmds { get; set; } = new();

        [XmlElement("macrotest")]
        public List<LegacyMacroTest> MacroTests { get; set; } = new();

        [XmlElement("items")]
        public List<LegacyItems> Items { get; set; } = new();

        [XmlElement("script-init")]
        public LegacyScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-name")]
        public LegacyScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public LegacyScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public LegacyRptMap RptMap { get; set; } = new();

        [XmlElement("reports")]
        public LegacyReports Reports { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 expr-script 节点
    /// </summary>
    public class LegacyExprScript
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

        [XmlAttribute("macroid")]
        public string Macroid { get; set; } = string.Empty;

        [XmlAttribute("dataset")]
        public string Dataset { get; set; } = string.Empty;

        [XmlAttribute("timegap")]
        public string Timegap { get; set; } = string.Empty;

        [XmlAttribute("retrytimes")]
        public string Retrytimes { get; set; } = string.Empty;

        [XmlAttribute("time-ignore")]
        public string TimeIgnore { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 commcmd 节点
    /// </summary>
    public class LegacyCommCmd
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("tkid")]
        public string Tkid { get; set; } = string.Empty;

        [XmlAttribute("show")]
        public string Show { get; set; } = string.Empty;

        [XmlAttribute("enable")]
        public string Enable { get; set; } = string.Empty;

        [XmlAttribute("exectype")]
        public string Exectype { get; set; } = string.Empty;

        [XmlAttribute("batch-item")]
        public string BatchItem { get; set; } = string.Empty;

        [XmlAttribute("mdv-test-each")]
        public string MdvTestEach { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("rw-optr")]
        public string RwOptr { get; set; } = string.Empty;

        [XmlAttribute("sort-soe")]
        public string SortSoe { get; set; } = string.Empty;

        [XmlAttribute("dsv-run-after-rst")]
        public string DsvRunAfterRst { get; set; } = string.Empty;

        [XmlAttribute("mgbrpt-cmd-mode")]
        public string MgbrptCmdMode { get; set; } = string.Empty;

        [XmlElement("script-init")]
        public LegacyScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-name")]
        public LegacyScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public LegacyScriptResult ScriptResult { get; set; } = new();

        [XmlElement("cmd")]
        public List<LegacyCmd> Cmds { get; set; } = new();

        [XmlElement("datas")]
        public LegacyDatas Datas { get; set; } = new();

        [XmlElement("dsv-script")]
        public LegacyDsvScript DsvScript { get; set; } = new();

        [XmlElement("rpt-map")]
        public LegacyRptMap RptMap { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 cmd 节点
    /// </summary>
    public class LegacyCmd
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("dataset-path")]
        public string DatasetPath { get; set; } = string.Empty;

        [XmlAttribute("delaybeforecmd")]
        public string DelayBeforeCmd { get; set; } = string.Empty;

        [XmlAttribute("delayaftercmd")]
        public string DelayAfterCmd { get; set; } = string.Empty;

        [XmlAttribute("delaybefortry")]
        public string DelayBeforTry { get; set; } = string.Empty;

        [XmlAttribute("maxretrytimes")]
        public string MaxRetryTimes { get; set; } = string.Empty;

        [XmlAttribute("retrytimes")]
        public string RetryTimes { get; set; } = string.Empty;

        [XmlAttribute("rpt-fill-no-repeat")]
        public string RptFillNoRepeat { get; set; } = string.Empty;

        [XmlAttribute("cal-mode")]
        public string CalMode { get; set; } = string.Empty;

        [XmlAttribute("timelong")]
        public string TimeLong { get; set; } = string.Empty;

        [XmlAttribute("timegap")]
        public string TimeGap { get; set; } = string.Empty;

        [XmlAttribute("usecurrsetdata")]
        public string UseCurrSetData { get; set; } = string.Empty;

        [XmlAttribute("usedeviceex")]
        public string UseDeviceEx { get; set; } = string.Empty;

        [XmlAttribute("begin-mode")]
        public string BeginMode { get; set; } = string.Empty;

        [XmlAttribute("use-connect")]
        public string UseConnect { get; set; } = string.Empty;

        [XmlElement("value")]
        public List<LegacyCmdValue> Values { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 cmd 下的 value 子节点
    /// </summary>
    public class LegacyCmdValue
    {
        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 datas 节点
    /// </summary>
    public class LegacyDatas
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 dsv-script 节点
    /// </summary>
    public class LegacyDsvScript
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("minocc")]
        public string MinOcc { get; set; } = string.Empty;

        [XmlAttribute("maxocc")]
        public string MaxOcc { get; set; } = string.Empty;

        [XmlAttribute("in-dataset")]
        public string InDataset { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlElement("eliminate")]
        public LegacyEliminate Eliminate { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 eliminate 节点
    /// </summary>
    public class LegacyEliminate
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("data-type")]
        public string DataType { get; set; } = string.Empty;

        [XmlAttribute("write-mode")]
        public string WriteMode { get; set; } = string.Empty;

        [XmlAttribute("index")]
        public string Index { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 macrotest 节点
    /// </summary>
    public class LegacyMacroTest
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("tkid")]
        public string Tkid { get; set; } = string.Empty;

        [XmlAttribute("show")]
        public string Show { get; set; } = string.Empty;

        [XmlAttribute("enable")]
        public string Enable { get; set; } = string.Empty;

        [XmlAttribute("exectype")]
        public string Exectype { get; set; } = string.Empty;

        [XmlAttribute("batch-item")]
        public string BatchItem { get; set; } = string.Empty;

        [XmlAttribute("mdv-test-each")]
        public string MdvTestEach { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("repeat-timers")]
        public string RepeatTimers { get; set; } = string.Empty;

        [XmlAttribute("cal-mode")]
        public string CalMode { get; set; } = string.Empty;

        [XmlAttribute("rpt-fill-no-repeat")]
        public string RptFillNoRepeat { get; set; } = string.Empty;

        [XmlElement("script-init")]
        public LegacyScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-name")]
        public LegacyScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public LegacyScriptResult ScriptResult { get; set; } = new();

        [XmlElement("para")]
        public List<LegacyPara> Paras { get; set; } = new();

        [XmlElement("rpt-map")]
        public LegacyRptMap RptMap { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 para 节点
    /// </summary>
    public class LegacyPara
    {
        [XmlAttribute("macroid")]
        public string Macroid { get; set; } = string.Empty;

        [XmlAttribute("testmode")]
        public string TestMode { get; set; } = string.Empty;

        [XmlElement("fparas")]
        public List<LegacyFPara> FParas { get; set; } = new();

        [XmlElement("fparas-usr")]
        public LegacyFParaUsr FParasUsr { get; set; } = new();

        [XmlElement("script")]
        public LegacyScript Script { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 fparas 节点
    /// </summary>
    public class LegacyFPara
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("para")]
        public List<LegacyParaItem> ParaItems { get; set; } = new();
    }

    /// <summary>
    /// 旧模板 fparas 下的 para 子节点
    /// </summary>
    public class LegacyParaItem
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlText]
        public string CDataContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 fparas-usr 节点
    /// </summary>
    public class LegacyFParaUsr
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 script 节点
    /// </summary>
    public class LegacyScript
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

        [XmlText]
        public string CDataContent { get; set; } = string.Empty;
    }

    /// <summary>
    /// 旧模板 reports 节点
    /// </summary>
    public class LegacyReports
    {
    }

    /// <summary>
    /// 旧模板 parameters 节点
    /// </summary>
    public class LegacyParameters
    {
        [XmlText]
        public string CDataContent { get; set; } = string.Empty;
    }
}
