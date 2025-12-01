using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;

namespace Poker.CMS.Report.Domain.DTOs.PlayerProfitRanking
{
    public class Filter : IExcelFilter 
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public ProfitType Type { get; set; }
        public List<ObjectId> ExcelIdList { get; set; }
        public SortDTO SortDTO { get; set; } = new SortDTO();
    }

    public enum ProfitType
    {
        Profit,
        Loss
    }
}