namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer
{
    public class PlayerTransferPDF : IPDFModel<PlayerTransferPDFContent>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public PlayerTransferPDFContent Content { get; set; }
    }
}