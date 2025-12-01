namespace Poker.CMS.Report.Infrastructure.Entities.Texas
{
    public class PrivateRoundLog
    {
        public string Id { get; set; }
        public int ServerId { get; set; }
        public string RoundId { get; set; }
        public string TableId { get; set; }
        public int MaxSeat { get; set; }
        public int SeaType { get; set; }
        public long MasterUid { get; set; }
        public int GoldType { get; set; }
        public long PotsAllGold { get; set; }
        public string PotsGold { get; set; }
        public DateTime RoundStartTime { get; set; }
        public DateTime RoundEndTime { get; set; }
        public int Rake { get; set; }
        public long RakeGold { get; set; }
        public int AllDealtTime { get; set; }
        public string WinnerNickname { get; set; }
        public int MaxCardType { get; set; }
        public int MaxCardScore { get; set; }
        public long MasterSplit { get; set; }
        public long MasterSplitGold { get; set; }
        public long MaxRakeGold { get; set; }
        public long MaxRakeGold4 { get; set; }
    }
}