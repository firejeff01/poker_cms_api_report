namespace Poker.CMS.Report.Domain.Models
{
    /// <summary>
    /// 代理商
    /// </summary>
    public class Agent
    {
        public Agent(int id, string agentName, string companyName, int gaId, string gaName, string gaCompanyName)
        {
            Id = id;
            AgentName = agentName;
            CompanyName = companyName;
            GaId = gaId;
            GaName = gaName;
            GaCompanyName = gaCompanyName;
        }

        public int Id { get; set; }

        public string AgentName { get; set; }

        public string CompanyName { get; set; }

        public int GaId { get; set; }

        public string GaName { get; set; }

        public string GaCompanyName { get; set; }

        //public int PublicSeaJoin { get; set; }

        //public long WarningThreshold { get; set; }

        //public Language Language { get; set; }
    }
}