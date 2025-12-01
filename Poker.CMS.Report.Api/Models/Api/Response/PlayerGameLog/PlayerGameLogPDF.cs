namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog
{
    public class PlayerGameLogPDF: IPDFModel<PlayerGameLog>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public PlayerGameLog Content { get; set; }
    }
}
