using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.GAProfit;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using QuestPDF.Fluent;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.GAProfit;
using Filter = Poker.CMS.Report.Domain.DTOs.AgentProfit.Filter;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryData = Poker.CMS.Report.Domain.DTOs.AgentProfit.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 總代理盈虧AppService
    /// </summary>
    public class GAProfitAppService : AgentProfitAppServiceBase, IGAProfitAppService
    {
        private readonly IStringLocalizer<GAProfitAppService> _localizer;
        private readonly IExcelService<QueryAgentProfitExcel, GAProfit> _excelService;
        private readonly IMapper _mapper;
        private readonly IReportService<MongoDBEntity.AgentProfitOld, MongoDBEntity.AgentProfitSummary, Filter, SummaryData> _reportService;
        private readonly IFilterFactory<Filter, ApiResponse.GAProfit> _filterFactory;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public GAProfitAppService(
            IStringLocalizer<GAProfitAppService> localizer,
            IExcelService<QueryAgentProfitExcel, GAProfit> excelService,
            IMapper mapper,
            IRoundLogService roundLogService,
            IReportService<MongoDBEntity.AgentProfitOld, MongoDBEntity.AgentProfitSummary, Filter, SummaryData> reportService,
            IFilterFactory<Filter, ApiResponse.GAProfit> filterFactory,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext)
            : base(localizer, mapper, roundLogService)
        {
            _localizer = localizer;
            _excelService = excelService;
            _mapper = mapper;
            _reportService = reportService;
            _filterFactory = filterFactory;
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region List

        public async Task<GAProfitResponse> GetListAsync(QueryAgentProfit query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<GAProfitResponse> GenerateListAsync(Filter filter)
        {
            (IEnumerable<MongoDBEntity.AgentProfitOld> list, long totalCount) = await _reportService.GetListAsync(filter);
            var summary = await _reportService.GetSummaryAsync(filter);
            var previousSummary = await GetPreviousSummaryAsync(filter);

            return new GAProfitResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiDataGA(list),
                Summary = ConvertToApiSummary(summary, previousSummary),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }

        private async Task<MongoDBEntity.AgentProfitSummary> GetPreviousSummaryAsync(Filter filter)
        {
            if (filter.DateMode == null)
                return new MongoDBEntity.AgentProfitSummary();

            var previousFilter = _reportService.GetPreviousFilter(filter);
            return await _reportService.GetSummaryAsync(previousFilter);
        }

        #endregion

        #region Excel

        public async Task<MemoryStream> GetExcelFileAsync(QueryAgentProfitExcel queryExcel)
        {
            var token = _requestContext.CancellationToken;
            token.ThrowIfCancellationRequested();

            queryExcel.Sort = SortField;
            var filter = await _filterFactory.CreateAsync(queryExcel);

            var count = await _reportService.GetCountAsync(filter);
            if (count > MaxExportRows)
                throw new BadRequestException(_localizer["excel_export_row_limit_exceeded", MaxExportRows]);

            int sheetCount = (int)Math.Ceiling(count / (double)MaxRowsPerSheet);
            for (int i = 0; i < sheetCount; i++)
            {
                token.ThrowIfCancellationRequested();

                var sheetData = await GetPagedData(filter, i, MaxRowsPerSheet, token);

                if (sheetData != null && sheetData.Any())
                    _excelService.AddSheet(queryExcel, sheetData, CreateSheetName(i));
            }

            return _excelService.GetExcelStream();
        }

        private async Task<IEnumerable<ApiResponse.GAProfit>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await _reportService.GetListAsync(filter);

            return ConvertToApiDataGA(list);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";

        #endregion

        #region PDF

        public async Task<byte[]> GetPDFAsync(string id)
        {
            var model = new GAProfitPDF
            {
                Id = id.ToString(),
                DownloadDate = DateTime.Now,
                Content = await GetPDFContent(id)
            };

            var document = new CMS.Report.Api.Services.PDFDocument<ApiResponse.GAProfitPDF, GAProfitPDFContent>(model, _localizer["GA Profit"], _localizer);
            return document.GeneratePdf();
        }

        private async Task<ApiResponse.GAProfitPDFContent> GetPDFContent(string id)
        {
            var record = await _reportService.GetRecordAsync(id);
            if (record == null)
                throw new BadRequestException(_localizer["No Data"]);

            return await ConvertToPDFContentGAAsync(record);
        }

        #endregion

        #region Convert to Api Response

        private ApiResponse.GAProfitSummary ConvertToApiSummary(MongoDBEntity.AgentProfitSummary summary, MongoDBEntity.AgentProfitSummary previous)
        {
            if (summary == null)
                return new ApiResponse.GAProfitSummary();

            return new ApiResponse.GAProfitSummary
            {
                IncomeGold = Formatter.GetAmount(summary.IncomeGold),
                GASplitGold = Formatter.GetAmount(summary.GASplitGold),
                IncomeGoldPrevious = Formatter.GetAmount(previous.IncomeGold),
                GASplitGoldPrevious = Formatter.GetAmount(previous.GASplitGold),
                IncomeGoldIncrease = Formatter.GetIncreasePercentage(summary.IncomeGold, previous.IncomeGold),
                GASplitGoldIncrease = Formatter.GetIncreasePercentage(summary.GASplitGold, previous.GASplitGold),
                IncomeGoldTrend = Formatter.GetDataTrend(summary.IncomeGold, previous.IncomeGold),
                IGASplitGoldTrend = Formatter.GetDataTrend(summary.GASplitGold, previous.GASplitGold)
            };
        }

        #endregion
    }
}
