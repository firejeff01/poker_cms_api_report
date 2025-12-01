using Poker.CMS.Report.Infrastructure.Entities.Interface;

namespace Poker.CMS.Report.Infrastructure.Entities.TexasEarnings
{
    public class AgentEarnings: IId
    {
        public long Id { get; set; }                              
        public short ServerId { get; set; }                      
        public string RoundId { get; set; }                       
        public long TableId { get; set; }                         
        public short GoldType { get; set; }                       
        public long PotsAllGold { get; set; }                     
        public short Rake { get; set; }                           
        public long AllRakeGold { get; set; }                     
        public long MasterUid { get; set; }                       
        public short MasterSplit { get; set; }                    
        public long MasterSplitGold { get; set; }                 
        public long SubTotal { get; set; }                        
        public int GaId { get; set; }                             
        public int AgentId { get; set; }                          
        public long AgentContributionGold { get; set; }          
        public short AgentContribution { get; set; }              
        public long AgentRakeGold { get; set; }                  
        public short AgentSplit { get; set; }                    
        public long AgentSplitGold { get; set; }               
        public short GaSplit { get; set; }                    
        public long GaSplitGold { get; set; }                     
        public DateTime CreateTime { get; set; }
        public short CmsGaGoldSplit { get; set; }
        public short CmsAgentGoldSplit { get; set; }
    }
}
