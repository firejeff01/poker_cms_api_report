namespace Poker.CMS.Report.Api.Models.Api.Response.GAProfit
{
    public class GAProfitPDF: IPDFModel<GAProfitPDFContent>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public GAProfitPDFContent Content { get; set; }
    }
}
