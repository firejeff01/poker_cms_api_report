using Poker.CMS.Common.Extensions;
using System.Runtime.CompilerServices;

namespace Poker.CMS.Report.Api.Attributes
{
    /// <summary>
    /// 定義 excel 欄位名稱
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class Excel : Attribute
    {
        /// <summary>
        /// 翻譯檔用的 key，如果沒有設定就拿屬性名稱轉蛇型
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// 對應前端的 excel_title，如果沒有設定就拿屬性名稱轉蛇型
        /// </summary>
        public string ExcelTitle { get; }

        public int Sort { get; private set; } = int.MaxValue;

        public Excel(
            string? key = null,
            string? excelTitle = null,
            [CallerMemberName] string? propertyName = null, 
            int sort = int.MaxValue)
        {
            if (propertyName == null)
            {
                throw new ArgumentNullException(nameof(propertyName));
            }
            // 如果 key 沒有設定，就用屬性名稱轉蛇形
            Key = string.IsNullOrWhiteSpace(key)
                ? propertyName.ToSnakeCase()
                : key!;

            // 如果 excelTitle 沒有設定，就用屬性名稱轉蛇形
            ExcelTitle = string.IsNullOrWhiteSpace(excelTitle)
                ? propertyName.ToSnakeCase()
                : excelTitle!;

            Sort = sort;
        }
    }
}
