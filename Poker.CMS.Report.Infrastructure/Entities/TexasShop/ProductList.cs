using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Infrastructure.Entities.TexasShop
{
    public class ProductList
    {
        public int Id { get; set; }
        public string AgentId { get; set; }
        public int SType { get; set; }
        public int SType1 { get; set; }
        public string NameP { get; set; }
        public string JsonP { get; set; }
        public string JsonP2 { get; set; }
        public GoldType GoldType { get; set; }
        public long CostGold { get; set; }
        public string ItemList { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public int ReleaseFl { get; set; }
        public int PurchaseLimit { get; set; }
        public int DelFl { get; set; }

    }
}
