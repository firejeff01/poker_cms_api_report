using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.TexasEarnings
{
    public class ShopEarnings : IId
    {
        public long Id { get; set; }
        public string OrderId { get; set; }
        public string AgentName { get; set; }
        public string? Account { get; set; }
        public string? Nickname { get; set; }
        public int GaId { get; set; }
        public int AgentId { get; set; }
        public long Uid { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public long Gold { get; set; }
        public int SystemSplit { get; set; }
        public long SystemSplitGold { get; set; }
        public int GaSplit { get; set; }
        public long GaSplitGold { get; set; }
        public int AgentSplit { get; set; }
        public long AgentSplitGold { get; set; }
        public DateTime CreateTime { get; set; }
        public int CmsGaShopSplit { get; set; }
        public int CmsAgentShopSplit { get; set; }
    }
}
