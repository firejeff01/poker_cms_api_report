namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface
{
    public interface ISummaryDbModel
    {
        public string Id { get; set; }

        public int? GaId { get; set; }

        public int? AgentId { get; set; }

        public DateTime StartDateTime { get; set; }

        public DateTime EndDateTime { get; set; }

        public DateTime UpdateTime { get; set; }

        public string DateMode { get; set; }
    }
}
