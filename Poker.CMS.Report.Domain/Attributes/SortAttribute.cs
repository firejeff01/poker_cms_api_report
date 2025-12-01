using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker.CMS.Report.Domain.Attributes
{
    /// <summary>
    /// 指定排序欄位, 用在當排序欄位是 Mongo DB 沒有的欄位時
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class SortAttribute : Attribute
    {
        public string Field { get; }

        public SortAttribute(string field)
        {
            if (string.IsNullOrWhiteSpace(field))
            {
                throw new ArgumentException("Field cannot be null or whitespace.", nameof(field));
            }
            Field = field;
        }
    }
}
