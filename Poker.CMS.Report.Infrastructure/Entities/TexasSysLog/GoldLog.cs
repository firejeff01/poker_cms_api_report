using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.TexasSysLog
{
    public class GoldLog: IId
    {
        public long Id { get; set; }

        public int Cause { get; set; }

        public int GaId { get; set; }

        public int AgentId { get; set; }

        public long GoldAdd { get; set; }

        public int GoldType { get; set; }

        public long Uid { get; set; }

        public long ClientUid { get; set; }

        public long GoldOld { get; set; }

        public long GoldNew { get; set; }

        public DateTime CreateTime { get; set; }

        public string Uid3 { get; set; }

        public int GameId { get; set; }

        public int ServerId { get; set; }

        public string RoundId { get; set; }

        public int ErrorCode { get; set; }

        public string OrderId { get; set; }
    }
}