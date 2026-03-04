using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace GuideBook.Helper.GBXML
{
    [XmlRoot("ATSTemplate")]
    public class ATSTemplate
    {
        // 根节点属性
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("devType")]
        public string DevType { get; set; } = string.Empty;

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

        // 子节点
        [XmlElement("dataset")]
        public List<GuideBookDataSet> Datasets { get; set; } = new();

        [XmlElement("GlobalParameters")]
        public GlobalParameters GlobalParameters { get; set; } = new();

        [XmlElement("InitScript")]
        public InitScript InitScript { get; set; } = new();

        [XmlElement("script-name")]
        public ScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public ScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public RptMap RptMap { get; set; } = new();

        [XmlElement("device")]
        public Device Device { get; set; } = new();
      
    }

    #region 子节点实体类
    /// <summary>
    /// dataset节点（测试仪定义）
    /// </summary>
    public class GuideBookDataSet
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
        public List<DataSetData> DataList { get; set; } = new();
    }

    /// <summary>
    /// dataset下的data子节点
    /// </summary>
    public class DataSetData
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
    }

    /// <summary>
    /// GlobalParameters全局数据节点
    /// </summary>
    public class GlobalParameters
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlElement("parameter")]
        public List<GlobalParameter> ParameterList { get; set; } = new();
    }

    /// <summary>
    /// GlobalParameters下的parameter子节点
    /// </summary>
    public class GlobalParameter
    {
        [XmlAttribute("ID")]
        public string ID { get; set; } = string.Empty;

        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("detail")]
        public string Detail { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>
    /// InitScript节点（CDATA内容）
    /// </summary>
    public class InitScript : CDataXmlBase
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;
    }

    /// <summary>
    /// script-name节点（CDATA内容）
    /// </summary>
    public class ScriptName : CDataXmlBase
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

    }

    /// <summary>
    /// script-result节点（CDATA内容）
    /// </summary>
    public class ScriptResult : CDataXmlBase
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;

    }

    /// <summary>
    /// rpt-map报表定义节点
    /// </summary>
    public class RptMap
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("data")]
        public List<RptMapData> DataList { get; set; } = new();
    }

    /// <summary>
    /// rpt-map下的data子节点
    /// </summary>
    public class RptMapData
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("precision")]
        public string Precision { get; set; } = string.Empty;

        [XmlElement("bkmk")]
        public List<RptMapBkmk> BkmkList { get; set; } = new();
    }

    /// <summary>
    /// rpt-map data下的bkmk子节点
    /// </summary>
    public class RptMapBkmk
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
    /// device根节点
    /// </summary>
    public class Device
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("factory")]
        public string Factory { get; set; } = string.Empty;

        [XmlElement("DeviceModel")]
        public DeviceModel DeviceModel { get; set; } = new();
        [XmlElement("TestParameters")]
        public TestParameters TestParameters { get; set; } = new();

        [XmlElement("script-init")]
        public ScriptInit ScriptInit { get; set; } = new();
        [XmlElement("script-name")]
        public ScriptName ScriptName { get; set; } = new();

        [XmlElement("script-result")]
        public ScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public RptMap RptMap { get; set; } = new();

        [XmlElement("Group")]
        public List<Group> Groups { get; set; } = new();
    }

    /// <summary>
    /// DeviceModel节点
    /// </summary>
    public class DeviceModel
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
        public List<LDevice> LDevices { get; set; } = new();
    }

    /// <summary>
    /// ldevice节点
    /// </summary>
    public class LDevice
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("index")]
        public string Index { get; set; } = string.Empty;

        [XmlElement("dataset")]
        public List<DeviceDataSet> DataSets { get; set; } = new();
    }

    /// <summary>
    /// ldevice下的dataset节点（设备数据模型中的数据集）
    /// </summary>
    public class DeviceDataSet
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
        public List<DeviceData> DataList { get; set; } = new();
    }

    /// <summary>
    /// device dataset下的data子节点
    /// </summary>
    public class DeviceData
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
        public List<DeviceDataValue> ValueList { get; set; } = new();
    }

    /// <summary>
    /// device data下的value子节点
    /// </summary>
    public class DeviceDataValue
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
    /// TestParameters测试参数节点
    /// </summary>
    public class TestParameters
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("parameter")]
        public List<TestParameter> ParameterList { get; set; } = new();
    }

    /// <summary>
    /// TestParameters下的parameter子节点
    /// </summary>
    public class TestParameter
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
    /// script-init节点（CDATA内容）
    /// </summary>
    public class ScriptInit : CDataXmlBase
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("is-ref")]
        public string IsRef { get; set; } = string.Empty;
    }

    /// <summary>
    /// Group测试组节点
    /// </summary>
    public class Group
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("show")]
        public string Show { get; set; } = string.Empty;

        [XmlAttribute("enable")]
        public string Enable { get; set; } = string.Empty;

        [XmlElement("TestItem")]
        public List<TestItem> TestItems { get; set; } = new();

        [XmlElement("rpt-map")]
        public RptMap RptMap { get; set; } = new();

        [XmlElement("reports")]
        public Reports Reports { get; set; } = new();
        public Group Clone()
        {
            // 创建当前类型的XML序列化器
            XmlSerializer serializer = new XmlSerializer(this.GetType());

            // 使用内存流进行序列化和反序列化
            using (MemoryStream stream = new MemoryStream())
            {
                // 序列化当前对象到内存流
                serializer.Serialize(stream, this);

                // 重置流位置，准备反序列化
                stream.Position = 0;

                // 反序列化为新对象（深拷贝）
                return (Group)serializer.Deserialize(stream);
            }
        }
    }

    /// <summary>
    /// TestItem测试项节点
    /// </summary>
    public class TestItem
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("show")]
        public string Show { get; set; } = string.Empty;

        [XmlAttribute("enable")]
        public string Enable { get; set; } = string.Empty;

        [XmlAttribute("mdv-test-each")]
        public string MdvTestEach { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("sound-file")]
        public string SoundFile { get; set; } = string.Empty;

        [XmlAttribute("many-rpt-test-mode")]
        public string ManyRptTestMode { get; set; } = string.Empty;

        [XmlElement("datas")]
        public TestItemDatas Datas { get; set; } = new();

        [XmlElement("standard")]
        public Standard Standard { get; set; } = new();

        [XmlElement("SubItem")]
        public List<SubItem> SubItems { get; set; } = new();

        [XmlElement("rpt-map")]
        public RptMap RptMap { get; set; } = new();
        public TestItem Clone()
        {
            // 创建当前类型的XML序列化器
            XmlSerializer serializer = new XmlSerializer(this.GetType());

            // 使用内存流进行序列化和反序列化
            using (MemoryStream stream = new MemoryStream())
            {
                // 序列化当前对象到内存流
                serializer.Serialize(stream, this);

                // 重置流位置，准备反序列化
                stream.Position = 0;

                // 反序列化为新对象（深拷贝）
                return (TestItem)serializer.Deserialize(stream);
            }
        }
    }

    /// <summary>
    /// TestItem下的datas节点
    /// </summary>
    public class TestItemDatas
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlElement("data")]
        public List<TestItemData> DataList { get; set; } = new();
    }

    /// <summary>
    /// TestItem datas下的data子节点
    /// </summary>
    public class TestItemData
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

        [XmlAttribute("format")]
        public string Format { get; set; } = string.Empty;

        [XmlAttribute("remark")]
        public string Remark { get; set; } = string.Empty;

        [XmlAttribute("default")]
        public string Default { get; set; } = string.Empty;

        [XmlAttribute("reserved")]
        public string Reserved { get; set; } = string.Empty;

        [XmlAttribute("time")]
        public string Time { get; set; } = string.Empty;
    }

    /// <summary>
    /// standard空节点（占位用）
    /// </summary>
    public class Standard
    {
        // 空节点，无属性和子节点
    }

    /// <summary>
    /// SubItem子测试项节点
    /// </summary>
    public class SubItem
    {
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        [XmlAttribute("type")]
        public string Type { get; set; } = string.Empty;

        [XmlAttribute("id")]
        public string Id { get; set; } = string.Empty;

        [XmlAttribute("moduleId")]
        public string ModuleId { get; set; } = string.Empty;

        [XmlAttribute("para-type")]
        public string ParaType { get; set; } = string.Empty;

        [XmlAttribute("funcID")]
        public string FuncID { get; set; } = string.Empty;

        [XmlAttribute("result-file")]
        public string ResultFile { get; set; } = string.Empty;

        [XmlElement("script-init")]
        public ScriptInit ScriptInit { get; set; } = new();

        [XmlElement("script-result")]
        public ScriptResult ScriptResult { get; set; } = new();

        [XmlElement("rpt-map")]
        public RptMap RptMap { get; set; } = new();
        [XmlElement("parameters")]
        public Parameters Parameters {  get; set; } = new();
        public SubItem Clone()
        {
            // 创建当前类型的XML序列化器
            XmlSerializer serializer = new XmlSerializer(this.GetType());

            // 使用内存流进行序列化和反序列化
            using (MemoryStream stream = new MemoryStream())
            {
                // 序列化当前对象到内存流
                serializer.Serialize(stream, this);

                // 重置流位置，准备反序列化
                stream.Position = 0;

                // 反序列化为新对象（深拷贝）
                return (SubItem)serializer.Deserialize(stream);
            }
        }


    }

    /// <summary>
    /// reports空节点（占位用）
    /// </summary>
    public class Reports
    {
        // 空节点，无属性和子节点
    }
    public class Parameters:CDataXmlBase
    { 
    }
    #endregion


}