using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLogDetail;
using Poker.CMS.Report.Api.Services;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Helpers;
using Poker.CMS.Report.Domain.Services;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using QuestPDF.Fluent;

using ApiRequest = Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog;

using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

using Filter = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.Filter;
using Main = Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLogDetail.Main;
using RoundLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.RoundLog;
using RoundSeatLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.RoundSeatLog;
using SummaryData = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// RoundSeatLogAppService
    /// </summary>
    /// <seealso cref="RoundSeatLogAppServiceBase" />
    /// <seealso cref="IRoundSeatLogAppService" />
    public class RoundSeatLogAppService : RoundSeatLogAppServiceBase, IRoundSeatLogAppService
    {
        private readonly IReportService<DbModel.RoundSeatLog, DbModel.RoundSeatLogSummary, Filter, SummaryData> _reportService;
        private readonly IRoundSeatLogService _service;
        private readonly IMigrateProcessorEndTime<DbModel.RoundSeatLog> _migrateProcessor;
        private readonly IMapper _mapper;
        private readonly IExcelService<ApiRequest.QueryRoundSeatLogExcel, ApiResponse.RoundSeatLogExcel> _excelService;
        private readonly IAgentService _agentService;
        private readonly IStringLocalizer _localizer;
        private readonly IRoundLogService _roundLogService;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        private readonly IFilterFactory<Filter, ApiResponse.RoundSeatLog> _filterFactory;

        public RoundSeatLogAppService(
            IRoundSeatLogService service,
            IMigrateProcessorEndTime<DbModel.RoundSeatLog> migrateProcessor,
            IMapper mapper,
            IExcelService<ApiRequest.QueryRoundSeatLogExcel, ApiResponse.RoundSeatLogExcel> excelService,
            IAgentService agentService,
            IStringLocalizer localizer,
            IReportService<DbModel.RoundSeatLog, DbModel.RoundSeatLogSummary, Filter, SummaryData> reportService,
            IFilterFactory<Filter, ApiResponse.RoundSeatLog> filterFactory,
            IRoundLogService roundLogService,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext
        )
        {
            _agentService = agentService;
            _service = service;
            _migrateProcessor = migrateProcessor;
            _mapper = mapper;
            _excelService = excelService;
            _agentService = agentService;
            _localizer = localizer;
            _reportService = reportService;
            _filterFactory = filterFactory;
            _roundLogService = roundLogService;
            _requestContext = requestContext;
            SortField = excelSettings.Value.SortField;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region Excel

        /// <summary>
        /// 取得列表的 excel 資料  (不分頁, 金額類型欄位不格式化)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(ApiRequest.QueryRoundSeatLogExcel query)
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

        private async Task<IEnumerable<ApiResponse.RoundSeatLogExcel>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await _reportService.GetListAsync(filter);

            return ConvertToExcel(list);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";

        private static string GetExcelContributionRatio(long contributionRatio, long contribution, long potsAllGold)
        {
            return $"{Formatter.GetPercentage(contributionRatio)} {Formatter.GetAmount(contribution)}/{Formatter.GetAmount(potsAllGold)}";
        }

        #endregion Excel

        #region List

        /// <summary>
        /// 取得清單與彙總 (V2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<RoundSeatLogResponse> GetListAsync(QueryRoundSeatLog query)
        {
            var filter = await _filterFactory.CreateAsync(query);

            if (!string.IsNullOrEmpty(filter.AgentName))
            {
                var agents = _agentService.GetAgents();
                var agent = agents.FirstOrDefault(x => x.AgentName == filter.AgentName);
                filter.AgentId = agent?.Id ?? -1;
            }

            return await GenerateListAsync(filter);
        }

        private async Task<RoundSeatLogResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<DbModel.RoundSeatLog> list, long totalCount) = await _reportService.GetListAsync(filter);

            // 取得當前區間的彙總
            var summary = await _reportService.GetSummaryAsync(filter);

            // 取得前一個時間區間的彙總
            var previousSummary = await _reportService.GetPreviousSummaryAsync(filter);

            return new RoundSeatLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiData(list),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty,
                Summary = ConvertToApiSummary(summary, previousSummary)
            };
        }

        /// <summary>
        /// 取得清單與彙總
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<ApiResponse.RoundSeatLogResponseForAgent> GetListForAgent(ApiRequest.QueryRoundSeatLogForAgent query)
        {
            var filter = _mapper.Map<Filter>(query);
            return await GetListForAgent(filter);
        }

        private async Task<ApiResponse.RoundSeatLogResponseForAgent> GetListForAgent(Filter filter)
        {
            var response = new RoundSeatLogResponseForAgent();

            // 獲取清單與總筆數
            (IEnumerable<DbModel.RoundSeatLog> list, long totalCount) = await _reportService.GetListAsync(filter);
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

        #region PDF

        /// <summary>
        /// 取得PDF檔案
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<byte[]> GetPDF(string id)
        {
            var model = new ApiResponse.RoundSeatLogPDF<ApiResponse.RoundSeatLogPDFContent>();
            model.Id = id.ToString();
            model.DownloadDate = DateTime.Now;
            model.Content = await GetPDFContent(id);

            var document = new PDFDocument<ApiResponse.RoundSeatLogPDF<ApiResponse.RoundSeatLogPDFContent>, ApiResponse.RoundSeatLogPDFContent>(model, _localizer["Round Seat Log"], _localizer);

            var pdfBytes = document.GeneratePdf();

            return pdfBytes;
        }

        private async Task<ApiResponse.RoundSeatLogPDFContent> GetPDFContent(string id)
        {
            var data = await _reportService.GetRecordAsync(id);
            var record = ConvertToPDFContent(data);
            return record;
        }

        #endregion PDF

        #region Migrate

        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        /// <returns>資料筆數</returns>
        public async Task<long> Migrate(DateTime endTime)
        {
            var result = await _migrateProcessor.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
            {
                // 更新玩家牌局記錄統計
                await _service.UpdatePlayerGameLogFromDateAsync(DateTime.Today);

                // 更新牌局數統計
                await _service.UpdateRoundCountFromDateAsync(DateTime.Today);

                // 更新 本日/周/月 統計
                await _reportService.MigrateRealtimeSummaryAsync();                
            }

            // 更新玩家盈虧彙總(每小時)
            await _service.UpdatePlayerGameLogHourlySummaryAsync();

            // 更新玩家牌局記錄統計(每小時)
            await _service.UpdateRoundHourlySummaryAsync();

            // 更新玩家牌局記錄統計(24小時內)
            await _service.UpdateRoundDailySummaryAsync();

            return result.RecordCount;
        }

        #endregion Migrate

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

            var startDateTime = QueryDateMode.Yesterday.GetStartTime();

            // 更新玩家牌局記錄統計
            await _service.UpdatePlayerGameLogFromDateAsync(startDateTime);

            // 更新牌局數統計

            await _service.UpdateRoundCountFromDateAsync(startDateTime);
        }

        #endregion Update MongoDb Summary

        #region Converter

        private List<ApiResponse.RoundSeatLog> ConvertToApiData(IEnumerable<DbModel.RoundSeatLog> list)
        {
            var agentDictionary = GetAgentDictionary();

            var result = new List<ApiResponse.RoundSeatLog>(list.Count());
            foreach (var r in list)
            {
                result.Add(new ApiResponse.RoundSeatLog
                {
                    Id = r.Id.ToString(),
                    AgentName = agentDictionary[r.AgentId],
                    // CompanyName = r.CompanyName,
                    ClientUid = r.ClientUid.ToString(),
                    // Uid = r.Uid,
                    Nickname = r.Nickname,
                    RoundId = r.RoundId,
                    TableId = r.TableId,
                    //TableRound = $"{r.TableId}-{r.RoundId}",
                    SeaType = r.SeaType,
                    SeaTypeName = ((SeaType)r.SeaType).GetLocalizedDescription(),
                    TableType = r.TableType,
                    TableTypeName = ((TableType)r.TableType).GetLocalizedDescription(),
                    GameType = r.GameNickname,
                    Card = r.Card,
                    BoardCard0 = r.BoardCard0,
                    BoardCard1 = r.BoardCard1,
                    BoardCard2 = r.BoardCard2,
                    AF = r.AF,
                    PotsAllGold = Formatter.GetAmount(r.PotsAllGold),
                    GoldOld = Formatter.GetAmount(r.GoldOld),
                    GoldAdd = Formatter.GetAmount(r.GoldAdd),
                    GoldNew = Formatter.GetAmount(r.GoldNew),
                    Contribution = Formatter.GetAmount(r.Contribution),
                    ContributionRatio1 = Formatter.GetPercentage(r.ContributionRatio),
                    ContributionRatio2 = $"{Formatter.GetAmount(r.Contribution)}/{Formatter.GetAmount(r.PotsAllGold)}",
                    GoldType = Enum.GetName(typeof(GoldType), r.GoldType),
                    RoundEndTime = Formatter.GetLocalDateTime(r.RoundEndTime),
                    Rake = Formatter.GetPercentage(r.Rake),
                    BuyEvGold = Formatter.GetAmount(r.BuyEvGold == -1 ? 0 : r.BuyEvGold),
                    RakeGold = Formatter.GetAmount(r.RakeGold),
                    RoundRakeGold = Formatter.GetAmount(r.RoundRakeGold),
                    Ip = r.Ip,
                    Account = r.Account,
                    GameTypeName = $"{((ServerId)r.ServerId).GetLocalizedDescription()}({r.GameNickname})",
                    AFName = ((AF)r.AF).GetLocalizedDescription(),
                    RoundBelong = $"{((SeaType)r.SeaType).GetLocalizedDescription()}-{((TableType)r.TableType).GetLocalizedDescription()}"
                });
            }

            return result;
        }

        private List<ApiResponse.RoundSeatLogForAgent> ConvertToApiRecordForAgent(IEnumerable<DbModel.RoundSeatLog> list)
        {
            var result = new List<ApiResponse.RoundSeatLogForAgent>(list.ToList().Count);
            foreach (var r in list)
            {
                result.Add(new ApiResponse.RoundSeatLogForAgent
                {
                    Id = r.Pk,
                    Nickname = r.Nickname,
                    RoundId = r.RoundId,
                    TableId = r.TableId,
                    SeaType = r.SeaType,
                    TableType = r.TableType,
                    GameType = r.GameNickname,
                    Card = r.Card,
                    BoardCard0 = r.BoardCard0,
                    BoardCard1 = r.BoardCard1,
                    BoardCard2 = r.BoardCard2,
                    AF = r.AF,
                    PotsAllGold = r.PotsAllGold,
                    GoldOld = r.GoldOld,
                    GoldAdd = r.GoldAdd,
                    GoldNew = r.GoldNew,
                    Contribution = r.Contribution,
                    ContributionRatio1 = r.ContributionRatio,
                    GoldType = r.GoldType,
                    RoundEndTime = new DateTimeOffset(r.RoundEndTime).ToUnixTimeSeconds(),
                    Rake = r.Rake,
                    BuyEvGold = r.BuyEvGold == -1 ? 0 : r.BuyEvGold,
                    Account = r.Account,
                    RakeGold = r.RakeGold,
                    RoundRakeGold = r.RoundRakeGold
                });
            }

            return result;
        }

        private IEnumerable<ApiResponse.RoundSeatLogExcel> ConvertToExcel(IEnumerable<DbModel.RoundSeatLog> list)
        {
            var agentDictionary = GetAgentDictionary();

            return list.AsParallel().Select(r => new ApiResponse.RoundSeatLogExcel
            {
                AgentName = agentDictionary[r.AgentId],
                ClientUid = r.ClientUid.ToString(),
                Nickname = r.Nickname,
                TableId = r.TableId,
                RoundId = r.RoundId,
                RoundEndTime = Formatter.GetLocalDateTime(r.RoundEndTime),
                RoundBelong = $"{EnumCacheHelper.SeaTypeText[(SeaType)r.SeaType]}-{EnumCacheHelper.TableTypeText[(TableType)r.TableType]}",
                Card = PokerService.ConvertCardToPokerValue(r.Card, " "),
                BoardCard0 = PokerService.CombineCard(r.BoardCard0, r.BoardCard1, r.BoardCard2),
                AFName = EnumCacheHelper.AFDesc[(AF)r.AF],
                GoldOld = Formatter.GetAmountValue(r.GoldOld),
                GoldAdd = Formatter.GetAmountValue(r.GoldAdd),
                GoldNew = Formatter.GetAmountValue(r.GoldNew),
                PotsAllGold = Formatter.GetAmountValue(r.PotsAllGold),
                ContributionRatio = GetExcelContributionRatio(r.ContributionRatio, r.Contribution, r.PotsAllGold),
                GoldType = Enum.GetName(typeof(GoldType), r.GoldType),
                Rake = Formatter.GetPercentage(r.Rake),
                BuyEvGold = Formatter.GetAmountValue(r.BuyEvGold == -1 ? 0 : r.BuyEvGold),
                Ip = r.Ip,
                Account = r.Account,
                RakeGold = Formatter.GetAmountValue(r.RakeGold),
                RoundRakeGold = Formatter.GetAmountValue(r.RoundRakeGold),
                TableTypeName = EnumCacheHelper.TableTypeText[(TableType)r.TableType],
                SeaTypeName = EnumCacheHelper.SeaTypeText[(SeaType)r.SeaType],
                GameTypeName = $"{EnumCacheHelper.ServerDesc[(ServerId)r.ServerId]}({r.GameNickname})",
            });
        }

        private ApiResponse.RoundSeatLogPDFContent ConvertToPDFContent(DbModel.RoundSeatLog data)
        {
            var agentDictionary = GetAgentDictionary();

            var result = new ApiResponse.RoundSeatLogPDFContent
            {
                AgentName = agentDictionary[data.AgentId],
                ClientUid = data.ClientUid.ToString(),
                Nickname = data.Nickname,
                TableId = data.TableId,
                RoundId = data.RoundId,
                RoundEndTime = Formatter.GetLocalDateTime(data.RoundEndTime),
                RoundBelong = $"{((SeaType)data.SeaType).GetLocalizedDescription()}-{((TableType)data.TableType).GetLocalizedDescription()}",
                GameType = $"{((ServerId)data.ServerId).GetLocalizedDescription()}({data.GameNickname})",
                Card = PokerService.GetImagePathList(data.Card),
                BoardCard0 = PokerService.GetImagePathList(data.BoardCard0),
                BoardCard1 = PokerService.GetImagePathList(data.BoardCard1),
                BoardCard2 = PokerService.GetImagePathList(data.BoardCard2),
                AF = ((AF)data.AF).GetLocalizedDescription(),
                GoldOld = Formatter.GetAmount(data.GoldOld),
                GoldAdd = Formatter.GetAmount(data.GoldAdd),
                GoldNew = Formatter.GetAmount(data.GoldNew),
                PotsAllGold = Formatter.GetAmount(data.PotsAllGold),
                ContributionRatio = GetExcelContributionRatio(data.ContributionRatio, data.Contribution, data.PotsAllGold),
                GoldType = Enum.GetName(typeof(GoldType), data.GoldType),
                Rake = Formatter.GetPercentage(data.Rake),
                BuyEvGold = Formatter.GetAmountValue(data.BuyEvGold == -1 ? 0 : data.BuyEvGold),
                Ip = data.Ip,
                Account = data.Account,
                RakeGold = Formatter.GetAmount(data.RakeGold),
                RoundRakeGold = Formatter.GetAmount(data.RoundRakeGold),
            };
            return result;
        }

        #endregion Converter

        #region 牌局明細 Detail

        public async Task<BaseResponseGeneric<Main>> GetDetailAsync(string roundId)
        {
            var roundLog = await _roundLogService.GetAsync(roundId);
            var roundSeatLogs = await _service.GetByRoundIdAsync(roundId);

            var data = DetailConvertToApi(roundLog, roundSeatLogs.ToList());

            return new BaseResponseGeneric<Main>
            {
                Data = data,
            };
        }

        public Main DetailConvertToApi(RoundLog roundLog, List<RoundSeatLog> roundSeatLogs)
        {
            var stage0 = GetStage(ParseSteps(roundLog.GameLog0), roundSeatLogs, roundLog);
            var stage1 = GetStage(ParseSteps(roundLog.GameLog1), roundSeatLogs, roundLog);
            var stage2 = GetStage(ParseSteps(roundLog.GameLog2), roundSeatLogs, roundLog);
            var stage3 = GetStage(ParseSteps(roundLog.GameLog3), roundSeatLogs, roundLog);
            var stage4 = GetStage(ParseSteps(roundLog.GameLog4), roundSeatLogs, roundLog);

            var buyEvGold = roundSeatLogs.Sum(x => x.BuyEvGold == -1 ? 0 : x.BuyEvGold);
            var agentDictionary = GetAgentDictionary();
            var seats = roundSeatLogs
                .OrderBy(x => x.SeatId)
                .Select(seatLog => new Seat
                {
                    AgentName = agentDictionary.GetValueOrDefault(seatLog.AgentId, ""),
                    SeatId = seatLog.SeatId,
                    Nickname = seatLog.Nickname,
                    ClientUid = seatLog.ClientUid,
                    Card = seatLog.Card,
                    Ip = seatLog.Ip,
                    GoldAdd = Formatter.GetAmount(seatLog.GoldAdd),
                    ContributionRatio = Formatter.GetPercentage(seatLog.ContributionRatio),
                })
                .ToList();

            var result = new Main
            {
                RoundId = roundLog.RoundId,
                TableId = roundLog.TableId,
                RoundStartTime = Formatter.GetLocalDateTime(roundLog.RoundStartTime),
                RoundEndTime = Formatter.GetLocalDateTime(roundLog.RoundEndTime),
                SeaTypeName = roundLog.SeaType.GetText(),
                GameTypeName = roundLog.ServerId.GetText(),
                GameType = roundSeatLogs.First().GameNickname,
                AFName = roundLog.AF.GetDescription(),
                BoardCard0 = roundLog.BoardCard0,
                BoardCard1 = roundLog.BoardCard1,
                BoardCard2 = roundLog.BoardCard2,
                Rake = Formatter.GetPercentage(roundLog.Rake),
                RakeGold = Formatter.GetAmount(roundLog.RakeGold),
                BuyEvGold = Formatter.GetAmount(buyEvGold),
                ProcessDetail = roundLog.Details,
                Seats = seats.OrderBy(x => x.SeatId),
                Stage0 = stage0,
                Stage1 = stage1,
                Stage2 = stage2,
                Stage3 = stage3,
                Stage4 = stage4,
            };

            return result;
        }

        /// <summary>
        /// round_log 的 game_log_1 ~ game_log_4 資料結構
        /// 下面是 zoo 的註解
        /// cause=4, data1=相關獎池編號, data2=第幾組分牌
        /// cause=20 ~ 30, data1=相關獎池編號, data2=第幾組分牌
        /// cause=31 分幾付牌, data2=要分幾付牌
        /// cause=32 是否同意分牌, data2=0 不同意, data2=1 同意
        /// cause=33 購買EV保險, data2=買了多少EV保險, 0=沒有買
        /// </summary>
        private record GameLog(
          long UnixTimestamp,
          int Ms,
          int SeatId,
          GoldCause Cause,
          long Amount,
          int Pot,
          long PotAmount);

        /// <summary>
        /// 處理 round_log 的 game_log_1 ~ game_log_4
        /// 7 個逗點分一組，並映射成 GameLog record
        /// input 資料範例 1747151985,499,1,20,-1000,-1,0,1747151985,551,2,21,-2000,-1,0
        /// </summary>
        private static IEnumerable<GameLog> ParseSteps(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Enumerable.Empty<GameLog>();

            return input
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(long.Parse)
                .Chunk(7)
                .Select(a => new GameLog(
                    UnixTimestamp: a[0],
                    Ms: (int)a[1],
                    SeatId: (int)a[2],
                    Cause: (GoldCause)a[3],
                    Amount: a[4],
                    Pot: (int)a[5],
                    PotAmount: (long)a[6]
                ));
        }

        private static Stage GetStage(IEnumerable<GameLog> gameLogs, List<RoundSeatLog> seatLogs, RoundLog roundLog)
        {
            var steps = new List<Step>();

            var stage = new Stage();

            foreach (var log in gameLogs)
            {
                if (log.Cause == GoldCause.CurrentPotAmount)
                {
                    stage.CurrentPoolAmount = Formatter.GetAmount(log.PotAmount);
                    continue;
                }
                else
                {
                    var seatLogsDict = seatLogs.ToDictionary(x => x.SeatId);
                    stage.Steps.Add(MapToStep(log, seatLogsDict[log.SeatId], roundLog));
                }
            }

            return stage;
        }

        private static Step MapToStep(GameLog gameLog, RoundSeatLog seatLog, RoundLog roundLog)
        {
            return new Step
            {
                SeatId = gameLog.SeatId,
                Action = gameLog.Cause.GetText(),
                Cause = gameLog.Cause,
                Nickname = seatLog.Nickname,
                GoldAdd = Formatter.GetAmount(gameLog.Amount),
                MaxCardType = gameLog.Cause == GoldCause.Settle ? PokerService.GetCardType(seatLog.MaxCardType, (ServerId)seatLog.ServerId) : null,
                MaxCard0 = gameLog.Cause == GoldCause.Settle ? PokerService.GetMaxCard(seatLog.MaxCard0) : null,
                MaxCard1 = gameLog.Cause == GoldCause.Settle ? PokerService.GetMaxCard(seatLog.MaxCard1) : null,
                MaxCard2 = gameLog.Cause == GoldCause.Settle ? PokerService.GetMaxCard(seatLog.MaxCard2) : null,
                IsBb = gameLog.SeatId == roundLog.BbSeat,
                IsSb = gameLog.SeatId == roundLog.SbSeat,
                PotAmount = gameLog.Cause == GoldCause.Settle ? Formatter.GetAmount(gameLog.Amount) : null,
                PotName = GetPotName(gameLog.Cause, gameLog.Pot),
            };
        }

        private static string GetPotName(GoldCause cause, int pot)
        {
            if (cause == GoldCause.Settle)
            {
                return pot == 0 ? PotType.MainPot.GetText() : $"{PotType.SidePot.GetText()}";
            }
            return string.Empty;
        }

        #endregion 牌局明細 Detail

        private Dictionary<int, string> GetAgentDictionary()
        {
            var agents = _agentService.GetAgents();
            return agents.ToDictionary(agent => agent.Id, agent => agent.AgentName);
        }
    }
}