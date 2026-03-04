using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace GuideBook.Helper.GBXML
{
    // 自定义特性：标记bool属性的XML映射规则
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class BoolXmlMappingAttribute : Attribute
    {
        // true对应的XML字符串值（比如"2"）
        public string TrueValue { get; }

        // false对应的XML字符串值（比如"3"）
        public string FalseValue { get; }

        // 构造函数：必须指定true/false的映射值
        public BoolXmlMappingAttribute(string trueValue, string falseValue)
        {
            TrueValue = trueValue;
            FalseValue = falseValue;
        }
    }
    public abstract class CustomXmlSerializableBase : IXmlSerializable
    {
        public XmlSchema GetSchema() => null;

        // 序列化：自动识别自定义特性，执行转换
        public void WriteXml(XmlWriter writer)
        {
            // 获取当前类的所有公共属性
            PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                // 跳过只读/只写属性
                if (!prop.CanRead || !prop.CanWrite) continue;

                object value = prop.GetValue(this);
                if (value == null) continue;

                // 处理带BoolXmlMappingAttribute的bool属性
                var boolMappingAttr = prop.GetCustomAttribute<BoolXmlMappingAttribute>();
                if (boolMappingAttr != null && prop.PropertyType == typeof(bool))
                {
                    bool boolValue = (bool)value;
                    // 按自定义规则转换为字符串
                    string xmlValue = boolValue ? boolMappingAttr.TrueValue : boolMappingAttr.FalseValue;
                    writer.WriteAttributeString(prop.Name, xmlValue);
                    continue;
                }

                // 处理基础类型（int/string/decimal等）的默认序列化
                if (prop.PropertyType.IsValueType || prop.PropertyType == typeof(string))
                {
                    writer.WriteAttributeString(prop.Name, value.ToString());
                }
            }
        }

        // 反序列化：自动识别自定义特性，执行转换
        public void ReadXml(XmlReader reader)
        {
            if (!reader.HasAttributes)
            {
                reader.ReadStartElement();
                return;
            }

            // 获取当前类的所有公共属性
            PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                // 跳过只写属性
                if (!prop.CanWrite) continue;

                string xmlValue = reader.GetAttribute(prop.Name);
                if (string.IsNullOrEmpty(xmlValue)) continue;

                // 处理带BoolXmlMappingAttribute的bool属性
                var boolMappingAttr = prop.GetCustomAttribute<BoolXmlMappingAttribute>();
                if (boolMappingAttr != null && prop.PropertyType == typeof(bool))
                {
                    bool boolValue = xmlValue == boolMappingAttr.TrueValue;
                    prop.SetValue(this, boolValue);
                    continue;
                }

                // 处理基础类型的默认反序列化（容错转换）
                try
                {
                    object convertedValue = Convert.ChangeType(xmlValue, prop.PropertyType);
                    prop.SetValue(this, convertedValue);
                }
                catch
                {
                    // 容错：转换失败时设默认值（根据业务调整）
                    prop.SetValue(this, Activator.CreateInstance(prop.PropertyType));
                }
            }

            // 跳过节点，避免解析报错
            reader.ReadStartElement();
        }
    }
}
