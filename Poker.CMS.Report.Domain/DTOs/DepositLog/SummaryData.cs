namespace Poker.CMS.Report.Domain.DTOs.DepositLog
{
    public class SummaryData
    {
        public long AddDeposit { get; set; }

        public int Count { get; set; }

        // TODO 移除
        public long LastPk { get; set; }
    }
}
