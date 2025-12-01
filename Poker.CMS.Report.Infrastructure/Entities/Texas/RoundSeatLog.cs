using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.Texas
{
    public class RoundSeatLog : IId
    {
        public long Id { get; set; }
        public string RoundId { get; set; }
        public short ServerId { get; set; }
        public string GameNickname { get; set; }
        public long TableId { get; set; }
        public DateTime TableCreateTime { get; set; }
        public short RuleId { get; set; }
        public short SeatId { get; set; }
        public int GaId { get; set; }
        public int AgentId { get; set; }
        public long Uid { get; set; }
        public string Card { get; set; }
        public string MaxCard0 { get; set; }
        public string MaxCard1 { get; set; }
        public string MaxCard2 { get; set; }
        public short AF { get; set; }
        public short GoldType { get; set; }
        public long BuyEvGold { get; set; }
        public long Contribution { get; set; }
        public long ContributionRatio { get; set; }
        public long PotsAllGold { get; set; }
        public long GoldOld { get; set; }
        public long GoldAdd { get; set; }
        public long GoldNew { get; set; }
        public DateTime RoundStartTime { get; set; }
        public DateTime RoundEndTime { get; set; }
        public string WinnerNickname { get; set; }
        public short MaxCardType { get; set; }
        public int MaxCardScore { get; set; }
        public short Fl { get; set; }
        public int AnteGold { get; set; }
        public int SbGold { get; set; }
        public int BbGold { get; set; }
        public short SeaType { get; set; }
        public short IsPublic { get; set; }
        public string CompanyName { get; set; }
        public long ClientUid { get; set; }
        public string Nickname { get; set; }
        public string BoardCard0 { get; set; }
        public string BoardCard1 { get; set; }
        public string BoardCard2 { get; set; }
        public short Rake { get; set; }
        public long RakeGold { get; set; }
        public long MasterSplitGold { get; set; }
        public short GaSplit { get; set; }
        public short AgentSplit { get; set; }
        public long AgentSplitGold { get; set; }
        public short GaEvSplit { get; set; }
        public short AgentEvSplit { get; set; }
        public long AgentEvSplitGold { get; set; }
        public long AgentSplitAllGold { get; set; }
        public string Ip { get; set; }
        public string MachineCode { get; set; }
        public long GaSplitGold { get; set; }
        public long GaEvSplitGold { get; set; }
        public int AllInSec { get; set; }
        public int AvgBetSec { get; set; }
        public int AvgBetErrorSec { get; set; }
        public int SeatSort { get; set; }
    }
}