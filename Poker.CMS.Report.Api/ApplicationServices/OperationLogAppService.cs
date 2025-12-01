using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.OperationLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.OperationLog;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Api.Models.Api.Response.OperationLog;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.OperationLog.Filter;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class OperationLogAppService : IOperationLogAppService
    {
        private readonly IMongoListHelper<OperationLog, Filter> _listHelper;
        private readonly IMapper _mapper;

        private readonly IFilterService _filterService;

        private readonly IStringLocalizer<OperationLogAppService> _localizer;

        public OperationLogAppService(
              IMongoListHelper<OperationLog, Filter> listHelper
            , IMapper mapper
            , IFilterService filterService
            , IStringLocalizer<OperationLogAppService> localizer)
        {
            _listHelper = listHelper;
            _mapper = mapper;
            _filterService = filterService;
            _localizer = localizer;
        }

        public async Task<BaseReportResponse<Record>> GetListAsync(Query query)
        {
            var filter = _mapper.Map<Filter>(query);
            filter.StartDateTime = _filterService.GetStartDate(filter);
            filter.EndDateTime = _filterService.GetEndTime(filter);

            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<BaseReportResponse<Record>> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<OperationLog> list, long totalCount) = await _listHelper.GetListAsync(filter);

            return new BaseReportResponse<Record>
            {
                RecordsTotal = (int)totalCount,
                Data = _mapper.Map<IEnumerable<Record>>(list),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }
    }
}