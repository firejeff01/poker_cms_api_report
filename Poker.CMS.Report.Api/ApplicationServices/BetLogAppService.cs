using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Request.BetLog;
using Poker.CMS.Report.Api.Models.Api.Response.BetLog;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using ApiRequest = Poker.CMS.Report.Api.Models.Api.Request.BetLog;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.BetLog;

using Filter = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.Filter;
using MongoDBData = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryData = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class BetLogAppService : IBetLogAppService
    {
        private readonly IStringLocalizer _localizer;
        private readonly IReportService<MongoDBData.RoundSeatLog, MongoDBData.RoundSeatLogSummary, Filter, SummaryData> _reportService;
        private readonly IAgentService _agentService;

        private readonly IExcelService<ApiRequest.QueryBetLogExcel, ApiResponse.BetLog> _excelService;
        private readonly IFilterFactory<Filter, BetLog> _filterFactory;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public BetLogAppService(
            IStringLocalizer localizer,
            IReportService<MongoDBData.RoundSeatLog, MongoDBData.RoundSeatLogSummary, Filter, SummaryData> reportService,
            IAgentService agentService,
            IFilterFactory<Filter, BetLog> filterFactory,
            IExcelService<ApiRequest.QueryBetLogExcel, ApiResponse.BetLog> excelService,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext
            )
        {
            _reportService = reportService;
            _localizer = localizer;
            _agentService = agentService;
            _filterFactory = filterFactory;
            _excelService = excelService;
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region List

        /// <summary>
        /// 取得清單與彙總
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<BetLogResponse> GetListAsync(QueryBetLog query)
        {
            var filter = await _filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<ApiResponse.BetLogResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<MongoDBData.RoundSeatLog> list, long totalCount) = await _reportService.GetListAsync(filter);

            return new BetLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiData(list),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty,
            };
        }

        /// <summary>
        /// 取得清單與彙總
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponse.BetLogResponseForAgent> GetListForAgent(AgentQueryBase query)
        {
            var filter = await _filterFactory.CreateAsync(query);

            return await GetListForAgent(filter);
        }

        private async Task<ApiResponse.BetLogResponseForAgent> GetListForAgent(Filter filter)
        {
            var response = new BetLogResponseForAgent();

            // 獲取清單與總筆數
            (IEnumerable<MongoDBData.RoundSeatLog> list, long totalCount) = await _reportService.GetListAsync(filter);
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
        /// 取得列表的 excel (v2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(QueryBetLogExcel query)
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

        private async Task<IEnumerable<ApiResponse.BetLog>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await _reportService.GetListAsync(filter);

            return ConvertToApiData(list, true);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";
        #endregion Excel

        #region Convert to API Model

        private List<ApiResponse.BetLog> ConvertToApiData(IEnumerable<MongoDBData.RoundSeatLog> list, bool isForExcel = false)
        {
            var agents = _agentService.GetAgents();
            var agentDictionary = agents.ToDictionary(agent => agent.Id, agent => agent.AgentName);

            var result = list
            .AsParallel() // 使用多核心 CPU
            .Select(r => new ApiResponse.BetLog
            {
                Id = r.Id.ToString(),
                BetId = r.BetId.ToString(),
                AgentName = agentDictionary.TryGetValue(r.AgentId, out var name) ? name : "--",
                Account = r.Account,
                RoundStartTime = Formatter.GetLocalDateTime(r.RoundStartTime),
                RoundEndTime = Formatter.GetLocalDateTime(r.RoundEndTime),
                RoundId = r.RoundId,
                GameType = r.GameNickname,
                GoldAdd = Formatter.GetAmountValue(r.GoldAdd),
                PotsAllGold = Formatter.GetAmountValue(r.PotsAllGold),
                Bets = Formatter.GetAmountValue(r.Contribution),
                Card = isForExcel ? PokerService.ConvertCardToPokerValue(r.Card, " ") : r.Card,
                BoardCard0 = isForExcel ? PokerService.CombineCard(r.BoardCard0, r.BoardCard1, r.BoardCard2) : r.BoardCard0,
                BoardCard1 = r.BoardCard1,
                BoardCard2 = r.BoardCard2,
                EvRevenue = Formatter.GetAmountValue(r.EvRevenueSplit),
                EVSplit = Formatter.GetPercentage(r.AgentEvSplit),
                RakeGold = Formatter.GetAmountValue(r.RakeGoldSplit),
                RakeSplit = Formatter.GetPercentage(r.AgentSplit),
                Rake = Formatter.GetPercentage(r.Rake),
                RakeAmount = Formatter.GetAmountValue(r.RakeGold)
            })
            .ToList();

            return result;
        }

        private List<ApiResponse.BetLogForAgent> ConvertToApiRecordForAgent(IEnumerable<MongoDBData.RoundSeatLog> list)
        {
            var result = new List<ApiResponse.BetLogForAgent>(list.ToList().Count);
            foreach (var r in list)
            {
                result.Add(new ApiResponse.BetLogForAgent
                {
                    BetId = r.BetId.ToString(),
                    Account = r.Account,
                    RoundEndTime = new DateTimeOffset(r.RoundEndTime).ToUnixTimeSeconds(),
                    RoundId = r.RoundId,
                    GameType = r.GameNickname,
                    GoldAdd = r.GoldAdd,
                    PotsAllGold = r.PotsAllGold,
                    Bets = r.Contribution,
                    Card = r.Card,
                    BoardCard0 = r.BoardCard0,
                    BoardCard1 = r.BoardCard1,
                    BoardCard2 = r.BoardCard2,

                    EvRevenue = r.EvRevenueSplit,
                    EVSplit = r.AgentEvSplit,

                    RakeGold = r.RakeGoldSplit,
                    RakeSplit = r.AgentSplit,

                    Rake = r.Rake,
                    RakeAmount = r.RakeGold
                });
            }

            return result;
        }

        #endregion Convert to API Model
    }
}