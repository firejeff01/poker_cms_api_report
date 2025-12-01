namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogPDF<T> : IPDFModel<T>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public T Content { get; set; }
    }
}
