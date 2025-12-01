namespace Poker.CMS.Report.Api.Models.Api.Response.AgentProfit
{
    public class AgentProfitPDF : IPDFModel<AgentProfitPDFContent>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public AgentProfitPDFContent Content { get; set; }
    }
}
