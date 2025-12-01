namespace Poker.CMS.Report.Api.Models.Api.Response
{
    public interface IPDFModel<TExcel>
    {
        public DateTime DownloadDate { get; set; }

        public string Id { get; set; }

        public TExcel Content { get; set; }
    }
}