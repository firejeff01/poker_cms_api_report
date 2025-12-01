using Autofac;
using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Response.ProfitLog;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Helpers;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using ApiRequest = Poker.CMS.Report.Api.Models.Api.Request.ProfitLog;

using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.ProfitLog;

using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.ProfitLog.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.ProfitLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class ProfitLogAppService : IProfitLogAppService
    {
        private readonly IReportService<DbModel.ProfitLog, DbModel.ProfitLogSummary, Filter, SummaryData> _reportService;
        private readonly IMapper _mapper;
        private readonly IExcelService<ApiRequest.QueryProfitLog, ApiResponse.ProfitLog> _excelService;
        private readonly IStringLocalizer _localizer;
        private readonly IFilterFactory<Filter, ProfitLog> _filterFactory;
        private readonly IMigrateProcessorEndTime<DbModel.ProfitLog> _goldLogProcessor;
        private readonly IMigrateProcessorEndTime<DbModel.ProfitLog> _shopEarningsProcessor;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public ProfitLogAppService(
            IReportService<DbModel.ProfitLog, DbModel.ProfitLogSummary, Filter, SummaryData> reportService,
            IMapper mapper,
            IExcelService<ApiRequest.QueryProfitLog, ApiResponse.ProfitLog> excelService,
            IStringLocalizer localizer,
            IFilterFactory<Filter, ProfitLog> filterFactory,
            ILifetimeScope scope,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext)
        {
            _reportService = reportService;
            _mapper = mapper;
            _excelService = excelService;
            _localizer = localizer;
            _filterFactory = filterFactory;
            _goldLogProcessor = scope.ResolveNamed<IMigrateProcessorEndTime<DbModel.ProfitLog>>("GoldLog");
            _shopEarningsProcessor = scope.ResolveNamed<IMigrateProcessorEndTime<DbModel.ProfitLog>>("ShopEarnings");
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region Migrate

        public async Task<long> Migrate(DateTime endTime)
        {
            var goldData = await _goldLogProcessor.MigrateListAsync(endTime);
            var shopData = await _shopEarningsProcessor.MigrateListAsync(endTime);

            if (goldData.RecordCount > 0 || shopData.RecordCount > 0)
                await _reportService.MigrateRealtimeSummaryAsync();

            return goldData.RecordCount + shopData.RecordCount; 
        }

        /// <summary>
        /// 更新上個月的彙總
        /// </summary>
        public async Task UpdateSummaryLastMonthAsync()
        {
            await _reportService.UpsertAsync(QueryDateMode.LastMonth);
        }

        /// <summary>
        /// 更新上週的彙總
        /// </summary>
        public async Task UpdateSummaryLastWeekAsync()
        {
            await _reportService.UpsertAsync(QueryDateMode.LastWeek);
        }

        /// <summary>
        /// 更新昨日彙總
        /// </summary>
        public async Task UpdateSummaryYesterdayAsync()
        {
            await _reportService.UpsertAsync(QueryDateMode.Yesterday);
        }

        #endregion Migrate

        #region GetList

        /// <summary>
        /// 取得清單與彙總 V2
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ProfitLogResponse> GetList(ApiRequest.QueryProfitLog query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<ProfitLogResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<DbModel.ProfitLog> list, long totalCount) = await _reportService.GetListAsync(filter);

            return new ProfitLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiRecord(list),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty,
            };
        }

        private List<ApiResponse.ProfitLog> ConvertToApiRecord(IEnumerable<DbModel.ProfitLog> list)
        {
            var result = new List<ApiResponse.ProfitLog>(list.ToList().Count);
            foreach (var r in list)
            {
                result.Add(new ApiResponse.ProfitLog
                {
                    Id = r.Id.ToString(),
                    OrderId = r.OrderId,
                    AgentName = r.AgentName,
                    Account = r.Account,
                    Cause = EnumCacheHelper.GoldCauseText[(GoldCause)r.Cause],
                    ShopRevenue = Formatter.GetAmountValue(r.ShopRevenue),
                    ShopSplit = Formatter.GetPercentage(r.ShopSplit),
                    HostWithdrawal = Formatter.GetAmountValue(r.HostWithdrawal),
                    Deposit = Formatter.GetAmountValue(r.Deposit),
                    Withdrawal = Formatter.GetAmountValue(r.Withdrawal),
                    DateTime = Formatter.GetLocalDateTime(r.DateTime)
                });
            }

            return result;
        }

        #endregion GetList

        #region GetListForAgent

        /// <summary>
        /// 取得清單與彙總
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponse.ProfitLogResponseForAgent> GetListForAgent(AgentQueryBase query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            return await GetListForAgent(filter);
        }

        private async Task<ApiResponse.ProfitLogResponseForAgent> GetListForAgent(Filter filter)
        {
            var response = new ProfitLogResponseForAgent();

            // 取得清單和總筆數
            (IEnumerable<DbModel.ProfitLog> list, long totalCount) = await _reportService.GetListAsync(filter);
            response.RecordsTotal = (int)totalCount;
            if (totalCount == 0)
            {
                response.Msg = _localizer["No Data"];
            }
            else
            {
                response.RecordsTotal = (int)totalCount;
                response.Data = ConvertToApiRecordForAgent(list);
            }

            return response;
        }

        private List<ApiResponse.ProfitLogForAgent> ConvertToApiRecordForAgent(IEnumerable<DbModel.ProfitLog> list)
        {
            var result = new List<ApiResponse.ProfitLogForAgent>(list.ToList().Count);
            foreach (var r in list)
            {
                result.Add(new ApiResponse.ProfitLogForAgent
                {
                    OrderId = r.OrderId,
                    Account = r.Account,
                    Cause = r.Cause,
                    ShopRevenue = r.ShopRevenue,
                    ShopSplit = r.ShopSplit,
                    HostWithdrawal = r.HostWithdrawal,
                    Deposit = r.Deposit,
                    Withdrawal = r.Withdrawal,
                    DateTime = new DateTimeOffset(r.DateTime).ToUnixTimeSeconds()
                });
            }

            return result;
        }

        #endregion GetListForAgent

        #region Excel

        /// <summary>
        /// 取得列表的 excel 資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(ApiRequest.QueryProfitLogExcel query)
        {
            var token = _requestContext.CancellationToken;
            token.ThrowIfCancellationRequested();

            query.Sort = SortField;
            var filter = await _filterFactory.CreateAsync(query);

            var count = await _reportService.GetCountAsync(filter);
            if (count > MaxExportRows)
                throw new BadRequestException(_localizer["excel_export_row_limit_exceeded", MaxExportRows]);

            int sheetCount = (int)Math.Ceiling(count / (double)MaxRowsPerSheet);
            for (int i = 0; i < sheetCount; i++)
            {
                token.ThrowIfCancellationRequested();

                var sheetData = await GetPagedData(filter, i, MaxRowsPerSheet, token);

                if (sheetData != null && sheetData.Any())
                    _excelService.AddSheet(query, sheetData, CreateSheetName(i));
            }

            return _excelService.GetExcelStream();
        }

        private async Task<IEnumerable<ApiResponse.ProfitLog>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await _reportService.GetListAsync(filter);

            return ConvertToApiRecord(list);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";

        #endregion Excel
    }
}