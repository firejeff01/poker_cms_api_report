namespace Poker.CMS.Report.Api.Models.Api.Response.DepositLog
{
    public class DepositLogPDF<T> : DepositLog, IPDFModel<T>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public T Content { get; set; }
    }
}
