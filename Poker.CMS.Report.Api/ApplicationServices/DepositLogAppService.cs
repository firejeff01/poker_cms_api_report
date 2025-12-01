using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.DepositLog;
using Poker.CMS.Report.Api.Models.Api.Response.DepositLog;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using QuestPDF.Fluent;

using ApiRequest = Poker.CMS.Report.Api.Models.Api.Request.DepositLog;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.DepositLog;

using Filter = Poker.CMS.Report.Domain.DTOs.DepositLog.Filter;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryData = Poker.CMS.Report.Domain.DTOs.DepositLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class DepositLogAppService : IDepositLogAppService
    {
        private readonly IReportService<MongoDBEntity.DepositLog, MongoDBEntity.DepositLogSummary, Filter, SummaryData> _reportService;
        private readonly IMigrateProcessorEndTime<MongoDBEntity.DepositLog> _migrateProcessor;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IExcelService<ApiRequest.QueryDepositLogExcel, ApiResponse.DepositLog> _excelService;
        private readonly IAgentService _agentService;
        private readonly IFilterFactory<Filter, ApiResponse.DepositLog> _filterFactory;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public DepositLogAppService(
            IMigrateProcessorEndTime<MongoDBEntity.DepositLog> migrateProcessor,
            IReportService<MongoDBEntity.DepositLog, MongoDBEntity.DepositLogSummary, Filter, SummaryData> reportService,
            IMapper mapper,
            IStringLocalizer localizer,
            IExcelService<ApiRequest.QueryDepositLogExcel, ApiResponse.DepositLog> excelService,
            IAgentService agentService,
            IFilterFactory<Filter, ApiResponse.DepositLog> filterFactory,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext)
        {
            _reportService = reportService;
            _migrateProcessor = migrateProcessor;
            _mapper = mapper;
            _localizer = localizer;
            _excelService = excelService;
            _agentService = agentService;
            _filterFactory = filterFactory;
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region Migration

        /// <summary>
        /// migrate to mongoDB
        /// </summary>
        /// <returns></returns>
        public async Task<long> Migrate(DateTime endTime)
        {
            var result = await _migrateProcessor.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
                await _reportService.MigrateRealtimeSummaryAsync();

            return result.RecordCount;
        }

        #endregion Migration

        #region Update MongoDb Summary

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

        #endregion Update MongoDb Summary

        #region List

        /// <summary>
        /// 依據查詢條件取得清單及彙總資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<DepositLogResponse> GetList(QueryDepositLog query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<DepositLogResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<MongoDBEntity.DepositLog> list, long totalCount) = await _reportService.GetListAsync(filter);

            // 取得當前區間的彙總
            var summary = await _reportService.GetSummaryAsync(filter);

            // 取得前一個時間區間的彙總
            var previousSummary = await _reportService.GetPreviousSummaryAsync(filter);

            var response = new DepositLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiData(list),
                Summary = ConvertToApiSummary(summary, previousSummary),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };

            return response;
        }

        #endregion List

        #region Excel

        /// <summary>
        /// 取得Excel檔案
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        //public async Task<byte[]> GetExcelFileAsync(QueryDepositLogExcel query)
        //{
        //    var filter = _mapper.Map<Filter>(query);

        //    var data = await GetExcelDataAsync(filter);

        //    if (!data.Any())
        //    {
        //        throw new BadRequestException("No Data");
        //    }

        //    return _excelService.GetExcelFile(query, data);
        //}

        /// <summary>
        /// 取得Excel檔案 (V2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(QueryDepositLogExcel query)
        {
            var token = _requestContext.CancellationToken;
            token.ThrowIfCancellationRequested();

            query.Sort = SortField;
            var filter = await _filterFactory.CreateAsync(query);

            var count = await _reportService.GetCountAsync(filter);
            if (count > MaxExportRows)
                throw new BadRequestException(_localizer["excel_export_row_limit_exceeded", MaxExportRows]);

            if (count == 0)
                throw new BadRequestException("No Data");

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

        private async Task<IEnumerable<DepositLog>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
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
        public async Task<byte[]> GetPDF(string id)
        {
            var model = new DepositLogPDF<DepositLogPDFContent>
            {
                Id = id.ToString(),
                DownloadDate = DateTime.Now,
                Content = await GetPDFContent(id)
            };

            var document = new Poker.CMS.Report.Api.Services.PDFDocument<DepositLogPDF<DepositLogPDFContent>, DepositLogPDFContent>(model, _localizer["Deposit Log"], _localizer);

            var pdfBytes = document.GeneratePdf();

            return pdfBytes;
        }

        private async Task<ApiResponse.DepositLogPDFContent> GetPDFContent(string id)
        {
            var data = await _reportService.GetRecordAsync(id);
            var record = ConvertToPDFContent(data);
            return record;
        }

        private IEnumerable<ApiResponse.DepositLog> ConvertToApiData(IEnumerable<MongoDBEntity.DepositLog> list)
        {
            var result = new List<ApiResponse.DepositLog>();
            var agents = _agentService.GetAgents();
            foreach (var item in list)
            {
                var agent = agents.First(x => x.Id == item.AgentId);

                var record = new ApiResponse.DepositLog
                {
                    Id = item.Id.ToString(),
                    AgentName = agent.AgentName,
                    CompanyName = agent.CompanyName,
                    ClientUid = item.ClientUid?.ToString() ?? "--", 
                    Account = item.Account ?? "--",
                    OldDeposit = Formatter.GetAmountValue(item.OldDeposit),
                    AddDeposit = Formatter.GetAmountValue(item.AddDeposit),
                    NewDeposit = Formatter.GetAmountValue(item.NewDeposit),
                    CauseText = ((GoldCause)item.Cause).GetLocalizedDescription(),
                    RoundId = string.IsNullOrEmpty(item.RoundId) ? "--": item.RoundId,
                    CreateTime = Formatter.GetLocalDateTime(item.CreateTime)
                };

                result.Add(record);
            }
            return result;
        }

        private DepositLogPDFContent ConvertToPDFContent(MongoDBEntity.DepositLog data)
        {
            var record = ConvertToApiData(new List<MongoDBEntity.DepositLog> { data }).First();

            return _mapper.Map<DepositLogPDFContent>(record);
        }

        private ApiResponse.DepositLogSummary ConvertToApiSummary(MongoDBEntity.DepositLogSummary summary, MongoDBEntity.DepositLogSummary previous)
        {
            var response = new ApiResponse.DepositLogSummary
            {
                AddDeposit = Formatter.GetAmount(summary.AddDeposit),
            };

            response.AddDepositPrevious = Formatter.GetAmount(previous.AddDeposit);
            response.AddDepositIncrease = Formatter.GetIncreasePercentage(summary.AddDeposit, previous.AddDeposit);
            response.AddDepositTrend = Formatter.GetDataTrend(summary.AddDeposit, previous.AddDeposit);

            return response;
        }

        #endregion Converter
    }
}