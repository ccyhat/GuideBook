using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace GuideBook.Helper.GBXML
{
    public class XMLHelper
    {
        public static T Deserialize<T>(string xmlPath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (StreamReader reader = new StreamReader(xmlPath))
            {
                return (T)serializer.Deserialize(reader);
            }
        }
        public static T Deserialize<T>(Stream reader)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            return (T)serializer.Deserialize(reader);

        }
        public static T DeserializeFromXmlFile<T>(string filePath, Encoding encoding = null)
        {
            
            // 默认使用GB2312编码，适配你的XML文件
            encoding ??= Encoding.GetEncoding("GB2312");
            var serializer = new XmlSerializer(typeof(T));

            // 关键：StreamReader指定GB2312编码
            using (var reader = new StreamReader(filePath, encoding))
            {
                return (T)serializer.Deserialize(reader);
            }
        }
        public static void Serialize<T>(string xmlPath,T obj)
        {
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add("", ""); // 移除默认命名空间

            // 配置XmlWriter，禁用XML声明
            var settings = new XmlWriterSettings
            {
                OmitXmlDeclaration = true, // 关键：不生成XML声明
                Indent = true, // 保持缩进格式
                Encoding = Encoding.UTF8
            };

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (XmlWriter writer = XmlWriter.Create(xmlPath, settings))
            {
                serializer.Serialize(writer, obj, namespaces);
            }
        }
    }
}
