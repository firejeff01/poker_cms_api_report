using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit
{
    public interface IQueryApiCupPlayerProfit : ISortable
    {
        int? AgentId { get; set; }
        string EndDateTime { get; set; }
        string StartDateTime { get; set; }
        public int? CupRuleId { get; set; }
        public CupServerId? ServerId { get; set; }
        public CupType? Type { get; set; }
    }
}