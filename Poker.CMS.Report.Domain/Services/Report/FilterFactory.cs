using AutoMapper;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Attributes;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using System.Reflection;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class FilterFactory<TFilter, TApiResponse> : IFilterFactory<TFilter, TApiResponse>
        where TFilter : class, IGaAgentReportFilter
    {
        private readonly IMapper _mapper;
        private readonly IFilterService _filterService;
        private readonly User _user;

        public FilterFactory(IMapper mapper
            , IFilterService filterService
            , ICurrentUserService currentUserService)
        {
            _mapper = mapper;
            _filterService = filterService;
            _user = currentUserService.User;
        }

        public async Task<TFilter> CreateAsync<TQuery>(TQuery query)
        {
            var endTime = await _filterService.GetEndTimeWithLimit(_mapper.Map<TFilter>(query));
            return MapAndInitializeFilter(query, endTime);
        }

        public TFilter CreateEndTimeNoLimit<TQuery>(TQuery query)
        {
            var endTime = _filterService.GetEndTime(_mapper.Map<TFilter>(query));
            return MapAndInitializeFilter(query, endTime);
        }

        private TFilter MapAndInitializeFilter<TQuery>(TQuery query, DateTime endTime)
        {
            var filter = _mapper.Map<TFilter>(query);
            filter.StartDateTime = _filterService.GetStartDate(filter);
            filter.EndDateTime = endTime;

            // 防呆：確保分頁與排序參數有效
            if (filter.SortDTO != null)
            {
                if (filter.SortDTO.Length <= 0)
                {
                    filter.SortDTO.Length = 25;
                }

                if (filter.SortDTO.Start < 0)
                {
                    filter.SortDTO.Start = 0;
                }
            }

            if (Enum.IsDefined(typeof(Role), _user.Role))
            {
                filter.GaId = _user.GaId;
                filter.AgentId = _user.AgentId;
            }

            if (filter.SortDTO != null && !string.IsNullOrEmpty(filter.SortDTO.Sort))
            {
                filter.SortDTO.Sort = ResolveSortField<TApiResponse>(filter.SortDTO.Sort);
            }

            return filter;
        }

        private string ResolveSortField<TModel>(string jsonSortField)
        {
            // 轉換 JSON property 為 Model property name
            var modelPropertyName = Poker.CMS.Common.Helpers.Converter
                .ConvertJsonPropertyToModelProperty<TApiResponse>(jsonSortField);

            if (string.IsNullOrEmpty(modelPropertyName))
                return jsonSortField;

            var property = typeof(TModel).GetProperty(modelPropertyName);
            var sortAttr = property?.GetCustomAttribute<SortAttribute>();

            return sortAttr?.Field ?? modelPropertyName;
        }
    }
}