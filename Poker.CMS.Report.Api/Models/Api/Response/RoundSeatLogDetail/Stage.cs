using System.Collections.Generic;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLogDetail
{
    /// <summary>
    /// 階段
    /// </summary>
    public class Stage
    {
        /// <summary>
        /// 當前獎池總金額 (有異動時才有值)
        /// </summary>
        public string? CurrentPoolAmount { get; set; }

        public List<Step> Steps { get; set; } = new List<Step>();
    }
}
