namespace Poker.CMS.Report.Api.Models.Api.Request
{
    public interface IDatetimeQuery
    {
        string StartDateTime { get; set; }
        string EndDateTime { get; set; }
    }
}
