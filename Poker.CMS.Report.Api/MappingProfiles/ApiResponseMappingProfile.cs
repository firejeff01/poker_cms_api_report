using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;

namespace Poker.CMS.Report.Api.MappingProfiles
{
    public class ApiResponseMappingProfile : Profile
    {
        public ApiResponseMappingProfile(IStringLocalizer localizer)
        {
            CreateMap<Poker.CMS.Common.OperationLog.OperationLog, Models.Api.Response.OperationLog.Record>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
              .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.SubModule) ? localizer[$"permission_module.{src.Module}"] : localizer[$"permission_module.{src.Module}"] +"-"+ localizer[$"permission_module.{src.SubModule}"]))
              .ForMember(dest => dest.ActionName, opt => opt.MapFrom(src => src.Action.GetText()))
              .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => Formatter.GetLocalDateTime(src.CreateTime)));
        }
    }
}