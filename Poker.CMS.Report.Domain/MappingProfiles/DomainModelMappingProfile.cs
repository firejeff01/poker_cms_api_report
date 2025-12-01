using AutoMapper;
using Agent = Poker.CMS.Report.Domain.Models.Agent;
using GA = Poker.CMS.Report.Domain.Models.GA;

namespace Poker.CMS.Report.Domain.MappingProfiles
{
    /// <summary>
    /// 從 Entity 轉換到 DomainModel 的 Mapping
    /// </summary>
    public class DomainModelMappingProfile : Profile
    {
        public DomainModelMappingProfile()
        {
            CreateMap<Agent, Agent>();
            CreateMap<GA, GA>();
        }
    }
}
