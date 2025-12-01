using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Api.Models.Api.Request
{
    public interface IAgentQueryBase : ISortable
    {
        int? AgentId { get; set; }
        string EndDateTime { get; set; }

        string StartDateTime { get; set; }
    }
}