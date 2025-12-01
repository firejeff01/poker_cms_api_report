using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.TexasSysLog
{
    public class DepositLog: IId
    {
        public long Id { get; set; }

        public int AgentId { get; set; }

        public long Uid { get; set; }

        public long OldDeposit { get; set; }

        public long AddDeposit { get; set; }

        public long NewDeposit { get; set; }

        public int Cause { get; set; }

        public DateTime CreateTime { get; set; }

        public string RoundId { get; set; }
    }
}
