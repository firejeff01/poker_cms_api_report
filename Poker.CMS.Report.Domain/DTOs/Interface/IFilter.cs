using MongoDB.Bson;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    public interface IFilter
    {
        QueryDateMode? DateMode { get; set; }
        DateTime EndDateTime { get; set; }
        DateTime StartDateTime { get; set; }
        List<ObjectId> ExcelIdList { get; set; }
    }
}