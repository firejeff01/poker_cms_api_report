using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker.CMS.Report.Domain.DTOs.Profit
{
    public class Filter :  IReportFilter
    {
        public QueryDateMode? DateMode { get; set; }
        public DateTime EndDateTime { get; set; }
        public DateTime StartDateTime { get; set; }
        public string? Search { get; set; }
        public bool IsGameReport { get; set; }
        public SortDTO SortDTO { get; set; } = new SortDTO();
    }
}
