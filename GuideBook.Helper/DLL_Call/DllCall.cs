using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GuideBook.Helper.DLL_Call
{
    // 根节点：dll-calls
    [XmlRoot("dll-calls")]
    public class DllCalls
    {
        // 子节点：多个dll-call
        [XmlElement("dll-call")]
        public List<DllCall> DllCallList { get; set; } = new ();
    }

    // dll-call节点
    public class DllCall
    {
        // XML属性：name
        [XmlAttribute("name")]
        public string Name { get; set; }=string.Empty;

        // XML属性：id
        [XmlAttribute("id")]
        public string Id { get; set; }=string.Empty ;

        // XML属性：dll
        [XmlAttribute("dll")]
        public string Dll { get; set; } = string.Empty;

        // XML属性：progid
        [XmlAttribute("progid")]
        public string ProgId { get; set; }=string.Empty ;

        // 子节点：多个func
        [XmlElement("func")]
        public List<Func> FuncList { get; set; } = new ();
    }

    // func节点
    public class Func
    {
        // XML属性：name
        [XmlAttribute("name")]
        public string Name { get; set; }=string.Empty;

        // XML属性：id
        [XmlAttribute("id")]
        public string Id { get; set; }=string .Empty ;

        // 子节点：paras（包含多个value）
        [XmlElement("paras")]
        public ValueCollection Paras { get; set; } = new ();

        // 子节点：results（包含多个value）
        [XmlElement("results")]
        public ValueCollection Results { get; set; } = new ();
    }

    // paras/results节点（统一封装value集合）
    public class ValueCollection
    {
        // 子节点：多个value
        [XmlElement("value")]
        public List<Value> ValueList { get; set; } = new();
    }

    // value节点
    public class Value
    {
        // XML属性：name
        [XmlAttribute("name")]
        public string Name { get; set; } = string.Empty;

        // XML属性：id
        [XmlAttribute("id")]
        public string Id { get; set; }=string .Empty ;

        // XML属性：data-type（映射为DataType，避免C#关键字冲突）
        [XmlAttribute("data-type")]
        public string DataType { get; set; }=string.Empty ;

        // XML属性：value（映射为ValueString，避免和类属性名冲突）
        [XmlAttribute("value")]
        public string ValueString { get; set; }=string.Empty ;
    }

}
