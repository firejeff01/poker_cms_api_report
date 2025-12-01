namespace Poker.CMS.Report.Domain.DTOs.Interface
{
    public interface IGaAgentReportFilter : IReportFilter
    {
        int? AgentId { get; set; }

        int? GaId { get; set; }
    }
}
