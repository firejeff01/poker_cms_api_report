using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.TexasEarnings
{
    public class SystemEVEarnings: IId
    {
        public long Id { get; set; }
        public short ServerId { get; set; } 
        public string RoundId { get; set; }
        public long TableId { get; set; }
        public int EvGaId { get; set; }
        public int EvAgentId { get; set; }
        public long EvUid { get; set; }
        public long AgentDeposit { get; set; }
        public short GoldType { get; set; }
        public long EvAllGold { get; set; }
        public long EvServiceFee { get; set; }
        public long GaEvSplit { get; set; }
        public long AgentEvSplit { get; set; }
        public long SystemSplitGold { get; set; }
        public long GaSplitGold { get; set; }
        public long AgentSplitGold { get; set; }
        public DateTime RoundEndTime { get; set; }
        public int CmsGaEvSplit { get; set; }
        public int CmsAgentEvSplit { get; set; }
    }
}
