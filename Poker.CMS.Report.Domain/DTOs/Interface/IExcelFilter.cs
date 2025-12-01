using MongoDB.Bson;

namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    public interface IExcelFilter
    {
        List<ObjectId> ExcelIdList { get; set; }
    }
}