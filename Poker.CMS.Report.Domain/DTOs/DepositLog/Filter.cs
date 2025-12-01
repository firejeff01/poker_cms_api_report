using MongoDB.Bson;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.DTOs.DepositLog
{
    public class Filter : ISummaryFilter, IGaAgentReportFilter, IExcelFilter
    {
        /// <summary>
        /// StartDateTime
        /// </summary>
        public DateTime StartDateTime { get; set; }

        /// <summary>
        /// EndDateTime
        /// </summary>
        public DateTime EndDateTime { get; set; }

        public new long? ClientUid { get; set; }
        public new QueryDateMode? DateMode { get; set; }

        public List<ObjectId> ExcelIdList { get; set; }
        public int? GaId { get; set; }

        public int? AgentId { get; set; }
        public ObjectId? Id { get; set; }

        public SortDTO SortDTO { get; set; } = new SortDTO();

        public long? LastPk { get; set; }

        public string Search { get; set; }
    }
}