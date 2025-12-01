using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer;
using Poker.CMS.Report.Api.Services;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Helpers;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using QuestPDF.Fluent;

using ApiRequest = Poker.CMS.Report.Api.Models.Api.Request.PlayerTransfer;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer;

using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerTransfer.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.PlayerTransfer.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 代理存提記錄 ==> 玩家轉帳記錄
    /// </summary>
    public class PlayerTransferAppService : IPlayerTransferAppService
    {
        private readonly IReportService<DbModel.AgentTransfer, DbModel.AgentTransferSummary, Filter, SummaryData> _reportService;
        private readonly IExcelService<ApiRequest.QueryPlayerTransferExcel, ApiResponse.PlayerTransfer> _excelService;
        private readonly IStringLocalizer _localizer;

        private readonly IMigrateProcessorEndTime<DbModel.GoldLog> _migrateProcessor;
        private readonly IMigrateProcessorEndTime<DbModel.AgentTransfer> _migrateProcessorAgentTransfer;

        private readonly IFilterFactory<Filter, ApiResponse.PlayerTransfer> _filterFactory;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public PlayerTransferAppService(
            IMigrateProcessorEndTime<DbModel.GoldLog> migrateProcessor,
            IMigrateProcessorEndTime<DbModel.AgentTransfer> migrateProcessorAgentTransfer,
            IExcelService<ApiRequest.QueryPlayerTransferExcel, ApiResponse.PlayerTransfer> excelService,
            IStringLocalizer localizer,
            IReportService<DbModel.AgentTransfer, DbModel.AgentTransferSummary, Filter, SummaryData> reportService,
            IFilterFactory<Filter, ApiResponse.PlayerTransfer> filterFactory,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext)
        {
            _migrateProcessor = migrateProcessor;
            _reportService = reportService;
            _excelService = excelService;
            _localizer = localizer;
            _filterFactory = filterFactory;
            _migrateProcessorAgentTransfer = migrateProcessorAgentTransfer;
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        /// <summary>
        /// 取得 Excel 檔案
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestException"></exception>
        public async Task<MemoryStream> GetExcelFileAsync(QueryPlayerTransferExcel query)
        {
            var token = _requestContext.CancellationToken;
            token.ThrowIfCancellationRequested();

            query.Sort = SortField;
            var filter = await _filterFactory.CreateAsync(query);

            var count = await _reportService.GetCountAsync(filter);
            if (count == 0)
            {
                throw new BadRequestException("No Data");
            }
            else if (count > MaxExportRows)
            {
                throw new BadRequestException(_localizer["excel_export_row_limit_exceeded", MaxExportRows]);
            }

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

        private async Task<IEnumerable<ApiResponse.PlayerTransfer>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await _reportService.GetListAsync(filter);

            return ConvertToApiData(list);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";

        /// <summary>
        /// 取得清單與彙總 (V2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<PlayerTransferResponse> GetList(QueryPlayerTransfer query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        /// <summary>
        /// 取得PDF檔案
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<byte[]> GetPDF(string id)
        {
            var model = new ApiResponse.PlayerTransferPDF();
            model.Id = id.ToString();
            model.DownloadDate = DateTime.Now;
            model.Content = await GetPDFContent(id);

            var document = new PDFDocument<ApiResponse.PlayerTransferPDF, ApiResponse.PlayerTransferPDFContent>(model, _localizer["player_transfer_log"], _localizer);

            var pdfBytes = document.GeneratePdf();

            return pdfBytes;
        }

        /// <summary>
        /// Migrate to MongoDB
        /// </summary>
        /// <returns>資料筆數</returns>
        public async Task<long> Migrate(DateTime endTime)
        {
            _ = await _migrateProcessor.MigrateListAsync(endTime);
            var result = await _migrateProcessorAgentTransfer.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
                await _reportService.MigrateRealtimeSummaryAsync();

            return result.RecordCount;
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

        private List<ApiResponse.PlayerTransfer> ConvertToApiData(IEnumerable<DbModel.AgentTransfer> list)
        {
            var result = list.Select(r => new ApiResponse.PlayerTransfer
            {
                Id = r.Id.ToString(),
                AgentName = r.AgentName,
                CompanyName = r.CompanyName,
                ClientUid = r.ClientUid.ToString(),
                Cause = (GoldCause)r.Cause,
                CauseName = EnumCacheHelper.GoldCauseText[(GoldCause)r.Cause],
                GoldOld = Formatter.GetAmountValue(r.GoldOld),
                GoldAdd = Formatter.GetAmountValue(r.GoldAdd),
                GoldNew = Formatter.GetAmountValue(r.GoldNew),
                CreateTime = Formatter.GetLocalDateTime(r.CreateTime),
                Account = r.Account,
                Status = r.ErrorCode == 1 ? true : false,
                StatusName = r.ErrorCode == 1 ? _localizer["success"] : _localizer["failed"],
                GoldType = r.GoldType,
                Currency = _localizer["USD"]
            });

            return result.ToList();
        }

        private ApiResponse.PlayerTransferPDFContent ConvertToPDFModel(DbModel.AgentTransfer data)
        {
            var result = new ApiResponse.PlayerTransferPDFContent
            {
                Id = data.ToString(),
                AgentName = data.AgentName,
                CompanyName = data.CompanyName,
                ClientUid = data.ClientUid.ToString(),
                Account = data.Account,
                CauseName = ((GoldCause)data.Cause).GetLocalizedDescription(),
                GoldOld = Formatter.GetAmount(data.GoldOld),
                GoldAdd = Formatter.GetAmount(data.GoldAdd),
                GoldNew = Formatter.GetAmount(data.GoldNew),
                CreateTime = Formatter.GetLocalDateTime(data.CreateTime),
                StatusName = data.ErrorCode == 1 ? _localizer["success"] : _localizer["failed"],
                GoldType = data.GoldType,
                Currency = _localizer["USD"]
            };

            return result;
        }

        private async Task<ApiResponse.PlayerTransferResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<DbModel.AgentTransfer> list, long totalCount) = await _reportService.GetListAsync(filter);

            var data = ConvertToApiData(list.ToList());

            // 取得當前區間的彙總
            var summary = await _reportService.GetSummaryAsync(filter);

            // 取得前一個時間區間的彙總
            var previousSummary = await _reportService.GetPreviousSummaryAsync(filter);

            return new PlayerTransferResponse
            {
                RecordsTotal = (int)totalCount,
                Data = data,
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty,
                Summary = ConvertToApiSummary(summary, previousSummary)
            };
        }

        private ApiResponse.AgentTransferSummary ConvertToApiSummary(DbModel.AgentTransferSummary summary, DbModel.AgentTransferSummary previous)
        {
            if (summary == null)
            {
                return new ApiResponse.AgentTransferSummary();
            }

            var response = new ApiResponse.AgentTransferSummary
            {
                Deposit = Formatter.GetAmount(summary.Deposit),
                Withdrawal = Formatter.GetAmount(summary.Withdrawal),
                DepositCount = summary.DepositCount,
                WithdrawalCount = summary.WithdrawalCount
            };

            response.DepositPrevious = Formatter.GetAmount(previous.Deposit);
            response.DepositCountPrevious = previous.DepositCount;
            response.DepositIncrease = Formatter.GetIncreasePercentage(summary.Deposit, previous.Deposit);
            response.DepositCountIncrease = Formatter.GetIncreasePercentage(summary.DepositCount, previous.DepositCount);
            response.DepositTrend = Formatter.GetDataTrend(summary.Deposit, previous.Deposit);
            response.DepositCountTrend = Formatter.GetDataTrend(summary.DepositCount, previous.DepositCount);

            response.WithdrawalPrevious = Formatter.GetAmount(previous.Withdrawal * -1);
            response.WithdrawalCountPrevious = previous.WithdrawalCount;
            response.WithdrawalIncrease = Formatter.GetIncreasePercentage(summary.Withdrawal * -1, previous.Withdrawal * -1);
            response.WithdrawalCountIncrease = Formatter.GetIncreasePercentage(summary.WithdrawalCount, previous.WithdrawalCount);
            response.WithdrawalTrend = Formatter.GetDataTrend(summary.Withdrawal * -1, previous.Withdrawal * -1);
            response.WithdrawalCountTrend = Formatter.GetDataTrend(summary.WithdrawalCount, previous.WithdrawalCount);

            return response;
        }

        private async Task<ApiResponse.PlayerTransferPDFContent> GetPDFContent(string id)
        {
            var data = await _reportService.GetRecordAsync(id);

            var record = ConvertToPDFModel(data);
            return record;
        }
    }
}