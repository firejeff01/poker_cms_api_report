using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.Texas
{
    public class RoundLog: IId
    {
        public long Id { get; set; }

        public long TableId { get; set; }

        public int ServerId { get; set; }

        public string RoundId { get; set; }

        public DateTime TableCreateTime { get; set; }

        public int RuleId { get; set; }

        public int MaxSeat { get; set; }

        public int SeaType { get; set; }

        public int IsPublic { get; set; }

        public int MasterUid { get; set; }

        public int AF { get; set; }

        public int GoldType { get; set; }

        public long SbGold { get; set; }

        public long BbGold { get; set; }

        public long AnteGold { get; set; }

        public int DealerSeat { get; set; }

        public int SbSeat { get; set; }

        public int BbSeat { get; set; }

        public long PotsAllGold { get; set; }

        public string PotsGold { get; set; }

        public string BoardCard0 { get; set; }

        public string BoardCard1 { get; set; }

        public string BoardCard2 { get; set; }

        public DateTime RoundStartTime { get; set; }

        public DateTime RoundEndTime { get; set; }

        public string Details { get; set; }

        public int Rake { get; set; }

        public long RakeGold { get; set; }

        public long ev_gold { get; set; }

        public int AllDealtTime { get; set; }

        public int EvBuyCount { get; set; }

        public int EvSuckOutCount { get; set; }

        public string GameLog0 { get; set; }

        public string GameLog1 { get; set; }

        public string GameLog2 { get; set; }

        public string GameLog3 { get; set; }

        public string GameLog4 { get; set; }

        public string WinnerNickname { get; set; }

        public int MaxCardType { get; set; }

        public int MaxCardScore { get; set; }

        public long MasterSplit { get; set; }

        public long MasterSplitGold { get; set; }

        public long SystemSplitGold { get; set; }

        public long MaxRakeGold { get; set; }

        public long MaxRakeGold4 { get; set; }
    }
}