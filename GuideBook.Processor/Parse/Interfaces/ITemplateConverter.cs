using GuideBook.Helper.GBXML;

namespace GuideBook.Processor.Parse.Interfaces
{
    /// <summary>
    /// 旧模板格式转换服务接口
    /// </summary>
    public interface ITemplateConverter
    {
        /// <summary>
        /// 将旧模板文件转换为新的 ATSTemplate 格式
        /// </summary>
        /// <param name="legacyFilePath">旧模板文件路径</param>
        /// <returns>转换后的新模板对象</returns>
        Task<ATSTemplate> ConvertFromLegacyAsync(string legacyFilePath);
    }
}
