using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.Texas
{
    public class EVLog : IId
    {
        public long Id { get; set; }
        public long TableId { get; set; }
        public int GaId { get; set; }
        public int AgentId { get; set; }
        //public string AgentName { get; set; }
        //public string Nickname { get; set; }
        //public string Account { get; set; }
        public long Uid { get; set; }
        //public long ClientUid { get; set; }
        public string RoundId { get; set; }
        public int AllPots { get; set; }
        public int RoundType { get; set; }
        public string HandCard { get; set; }
        public string BoardCard { get; set; }
        public long PotsAllGold { get; set; }
        public long EvGold { get; set; }
        public long EvEarnings { get; set; }
        public long WinRate { get; set; }
        public int IsBuy { get; set; }
        public int IsWin { get; set; }
        public int GetPots { get; set; }
        public DateTime EvTime { get; set; }
        public DateTime RoundStartTime { get; set; }
        public DateTime RoundEndTime { get; set; }
    }
}
