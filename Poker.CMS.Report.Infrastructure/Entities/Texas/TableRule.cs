namespace Poker.CMS.Report.Infrastructure.Entities.Texas
{
    public class TableRule
    {
        public int ServerId { get; set; }
        public int RuleId { get; set; }
        public int RuleLv { get; set; }
        public int GoldType { get; set; }
        public long SbGold { get; set; }
        public long BbGold { get; set; }
        public long AnteGold { get; set; }
        public int MinPlayer { get; set; }
        public int MaxPlayer { get; set; }
        public long Rake { get; set; }
        public long MaxRakeGold { get; set; }
        public long MaxRakeGold4 { get; set; }
        public long MinBuyGold { get; set; }
        public long MaxBuyGold { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public int TimeBankSec { get; set; }
        public long TimeBankDaimond { get; set; }
    }
}
