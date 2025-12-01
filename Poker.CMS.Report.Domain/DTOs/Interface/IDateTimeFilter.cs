namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    public interface IDateTimeFilter
    {
        /// <summary>
        /// StartDateTime
        /// </summary>
        DateTime StartDateTime { get; set; }

        /// <summary>
        /// EndDateTime
        /// </summary>
        DateTime EndDateTime { get; set; }
    }
}
