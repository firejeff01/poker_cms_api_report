namespace Poker.CMS.Report.Domain.DTOs.PlayerTransfer
{
    public class SummaryData
    {
        public long Deposit { get; set; }

        public long Withdrawal { get; set; }

        public int DepositCount { get; set; }

        public int WithdrawalCount { get; set; }
    }
}
