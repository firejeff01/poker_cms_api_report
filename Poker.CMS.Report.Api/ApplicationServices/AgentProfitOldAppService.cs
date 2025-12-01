using System.IO;
using Autofac;
using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Request.OperationLog;
using Poker.CMS.Report.Api.Models.Api.Response.AgentProfit;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using QuestPDF.Fluent;

using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.AgentProfit;

using Filter = Poker.CMS.Report.Domain.DTOs.AgentProfit.Filter;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryData = Poker.CMS.Report.Domain.DTOs.AgentProfit.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 代理盈虧AppService
    /// </summary>
    public class AgentProfitOldAppService : AgentProfitAppServiceBase, IAgentProfitOldAppService
    {
        private readonly IStringLocalizer<AgentProfitOldAppService> _localizer;
        private readonly IExcelService<QueryAgentProfitExcel, AgentProfit> _excelService;
        private readonly IMapper _mapper;

        private readonly IMigrateProcessorEndTime<MongoDBEntity.AgentProfitOld> _migrateProcessorAgent;
        private readonly IMigrateProcessorEndTime<MongoDBEntity.AgentProfitOld> _migrateProcessorEv;

        private readonly IReportService<MongoDBEntity.AgentProfitOld, MongoDBEntity.AgentProfitSummary, Filter, SummaryData> _reportService;

        private readonly IFilterFactory<Filter, ApiResponse.AgentProfit> _filterFactory;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public AgentProfitOldAppService(
            IStringLocalizer<AgentProfitOldAppService> localizer,
            ILifetimeScope scope,
            IExcelService<QueryAgentProfitExcel, AgentProfit> excelService,
            IMapper mapper,
            IRoundLogService roundLogService,
            IReportService<MongoDBEntity.AgentProfitOld, MongoDBEntity.AgentProfitSummary, Filter, SummaryData> reportService,
            IFilterFactory<Filter, ApiResponse.AgentProfit> filterFactory,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext)
            : base(localizer, mapper, roundLogService)
        {
            _localizer = localizer;
            _excelService = excelService;
            _mapper = mapper;
            _migrateProcessorAgent = scope.ResolveNamed<IMigrateProcessorEndTime<MongoDBEntity.AgentProfitOld>>("agent");
            _migrateProcessorEv = scope.ResolveNamed<IMigrateProcessorEndTime<MongoDBEntity.AgentProfitOld>>("ev");
            _reportService = reportService;
            _filterFactory = filterFactory;
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region Migrate

        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        public async Task Migrate(DateTime endTime)
        {
            // Migrate agent earnings
            var agentData = await _migrateProcessorAgent.MigrateListAsync(endTime);

            // Migrate EV earnings
            var evData = await _migrateProcessorEv.MigrateListAsync(endTime);

            if (agentData.RecordCount > 0 || evData.RecordCount > 0)
            {
                await _reportService.MigrateRealtimeSummaryAsync();
            }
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

        #region List

        /// <summary>
        /// 依據查詢條件取得清單及彙總資料 (V2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<AgentProfitResponse> GetListAsync(QueryAgentProfit query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<AgentProfitResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<MongoDBEntity.AgentProfitOld> list, long totalCount) = await _reportService.GetListAsync(filter);

            // 取得當前區間的彙總
            var summary = await _reportService.GetSummaryAsync(filter);

            // 取得前一個時間區間的彙總
            var previousSummary = await _reportService.GetPreviousSummaryAsync(filter);

            return new AgentProfitResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiData(list),
                Summary = ConvertToApiSummary(summary, previousSummary),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }

        /// <summary>
        /// 依據查詢條件，取得代理商專用清單與總數
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<AgentProfitResponseForAgent> GetListForAgentAsync(QueryAgentProfitForAgent query)
        {
            var filter = _mapper.Map<Filter>(query);
            return await GenerateListForAgentAsync(filter);
        }

        private async Task<AgentProfitResponseForAgent> GenerateListForAgentAsync(Filter filter)
        {
            var response = new AgentProfitResponseForAgent();

            // 獲取清單與總筆數
            var (list, totalCount) = await _reportService.GetListAsync(filter);
            response.RecordsTotal = (int)totalCount;
            // 設定回應訊息與清單數據
            if (totalCount == 0)
            {
                response.Msg = _localizer["No Data"];
            }
            else
            {
                response.Data = ConvertToApiRecordForAgent(list);
            }

            return response;
        }

        #endregion List

        #region Excel

        /// <summary>
        /// 取得 excel 檔案 (V2)
        /// </summary>
        /// <param name="queryExcel"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(QueryAgentProfitExcel query)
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

        /// <summary>
        /// 取得 excel 內容
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<IEnumerable<ApiResponse.AgentProfit>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await _reportService.GetListAsync(filter);

            return ConvertToApiData(list);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";

        #endregion Excel

        #region PDF

        /// <summary>
        /// 取得PDF檔案
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<byte[]> GetPDFAsync(string id)
        {
            var model = new AgentProfitPDF
            {
                Id = id.ToString(),
                DownloadDate = DateTime.Now,
                Content = await GetPDFContent(id)
            };

            var document = new CMS.Report.Api.Services.PDFDocument<AgentProfitPDF, AgentProfitPDFContent>(model, _localizer["Agent Profit"], _localizer);

            var pdfBytes = document.GeneratePdf();

            return pdfBytes;
        }

        /// <summary>
        /// 取得PDF的內容
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<ApiResponse.AgentProfitPDFContent> GetPDFContent(string id)
        {
            var data = await _reportService.GetRecordAsync(id);
            if (data == null)
            {
                throw new BadRequestException(_localizer["No Data"]);
            }
            var record = await ConvertToPDFContentAsync(data);
            return record;
        }

        #endregion PDF

        #region Convert to Api Response

        private ApiResponse.AgentProfitSummary ConvertToApiSummary(MongoDBEntity.AgentProfitSummary summary, MongoDBEntity.AgentProfitSummary previous)
        {
            var response = new ApiResponse.AgentProfitSummary
            {
                SplitGold = Formatter.GetAmount(summary.SplitGold),
                IncomeGold = Formatter.GetAmount(summary.IncomeGold),
                AgentSplitGold = Formatter.GetAmount(summary.AgentSplitGold),

                IncomeGoldPrevious = Formatter.GetAmount(previous.IncomeGold),
                SplitGoldPrevious = Formatter.GetAmount(previous.SplitGold),
                AgentSplitGoldPrevious = Formatter.GetAmount(previous.AgentSplitGold),

                IncomeGoldIncrease = Formatter.GetIncreasePercentage(summary.IncomeGold, previous.IncomeGold),
                SplitGoldIncrease = Formatter.GetIncreasePercentage(summary.SplitGold, previous.SplitGold),
                AgentSplitGoldIncrease = Formatter.GetIncreasePercentage(summary.AgentSplitGold, previous.AgentSplitGold),

                IncomeGoldTrend = Formatter.GetDataTrend(summary.IncomeGold, previous.IncomeGold),
                AgentSplitGoldTrend = Formatter.GetDataTrend(summary.AgentSplitGold, previous.AgentSplitGold),
                SplitGoldTrend = Formatter.GetDataTrend(summary.SplitGold, previous.SplitGold)
            };

            return response;
        }

        private static List<ApiResponse.AgentProfitForAgent> ConvertToApiRecordForAgent(IEnumerable<MongoDBEntity.AgentProfitOld> list)
        {
            var result = list.Select(r => new ApiResponse.AgentProfitForAgent
            {
                RoundId = r.RoundId,
                ServerId = r.ServerId,
                TableId = r.TableId,
                GoldType = r.GoldType,
                IncomeType = r.IncomeTypeEnum,
                IncomeGold = r.IncomeGold,
                IncomeSplit = r.IncomeSplit,
                AgentSplitGold = r.AgentSplitGold,
                CreateTime = new DateTimeOffset(r.CreateTime).ToUnixTimeSeconds(),
                Account = r.Account ?? string.Empty,
            }).ToList();

            return result;
        }

        #endregion Convert to Api Response
    }
}