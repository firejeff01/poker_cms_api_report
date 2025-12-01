namespace Poker.CMS.Report.Api.Models.Api.Request
{
    public interface IQueryProfit
    {
        public string? Search { get; set; }
        public bool IsGameReport { get; set; }
    }
}
