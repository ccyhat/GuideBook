using GuideBook.Helper.GBXML;
using GuideBook.Helper.OLDGBXML;
using GuideBook.Processor.Parse.Interfaces;
using System.IO;
using System.Text;

namespace GuideBook.Processor.Parse
{
    /// <summary>
    /// 旧模板格式转换服务实现类
    /// </summary>
    public class TemplateConverter : ITemplateConverter
    {
        public Task<ATSTemplate> ConvertFromLegacyAsync(string legacyFilePath)
        {         
            try
            {
                var legacyTemplate = XMLHelper.DeserializeFromXmlFile<LegacyGuideBook>(legacyFilePath, Encoding.GetEncoding("GB2312"));
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"读取旧模板文件失败：{ex.Message}", ex);
            }
            return Task.FromResult(new ATSTemplate());
        }

    }
}
