using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerGameLog;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.DTOs.RoundSeatLog;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;
using QuestPDF.Fluent;

using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.PlayerGameLog;

using Filter = Poker.CMS.Report.Domain.DTOs.PlayerGameLog.Filter;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryDbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB.RoundSeatLogSummary;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 玩家牌局記錄
    /// </summary>
    public class PlayerGameLogAppService : RoundSeatLogAppServiceBase, IPlayerGameLogAppService
    {
        private readonly IAgentService _agentService;
        private readonly IRoundSeatLogService _roundSeatLogService;
        private readonly IStringLocalizer _localizer;

        private readonly IMapper _mapper;
        private readonly IExcelService<QueryPlayerGameLogExcel, ApiResponse.PlayerGameLog> _excelService;
        private readonly IMongoQueryHelper<MongoDBEntity.PlayerGameLog> _sortService;
        private readonly IMongoDbRepository _mongoDb;

        private readonly IReportService<Infrastructure.Entities.MongoDB.PlayerGameLog, SummaryDbModel, Filter, SummaryData> _reportService;
        private readonly IReportFactory<Infrastructure.Entities.MongoDB.PlayerGameLog, Filter, SummaryData> _reportFactory;
        private readonly IFilterFactory<Filter, ApiResponse.PlayerGameLog> _filterFactory;
        private readonly ILinqListHelper<ApiResponse.PlayerGameLog, ApiResponse.PlayerGameLog> _linqListHelper;
        private readonly IRequestContext _requestContext;
        private readonly int MaxRowsPerSheet;
        private readonly int MaxExportRows;

        public PlayerGameLogAppService(
            IAgentService agentService,
            IRoundSeatLogService roundSeatLogService,
            IStringLocalizer localizer,
            IMapper mapper,
            IExcelService<QueryPlayerGameLogExcel, ApiResponse.PlayerGameLog> excelService,
            IMongoQueryHelper<Infrastructure.Entities.MongoDB.PlayerGameLog> sortService,
            IMongoDbRepository mongoDb,
            IReportService<Infrastructure.Entities.MongoDB.PlayerGameLog, SummaryDbModel, Filter, SummaryData> reportService,
            IFilterFactory<Filter, ApiResponse.PlayerGameLog> filterFactory,
            IReportFactory<Infrastructure.Entities.MongoDB.PlayerGameLog, Filter, SummaryData> reportFactory,
            ILinqListHelper<ApiResponse.PlayerGameLog, ApiResponse.PlayerGameLog> linqListHelper,
            IOptions<ExcelSettings> excelSettings,
            IRequestContext requestContext) : base()
        {
            _agentService = agentService;
            _roundSeatLogService = roundSeatLogService;
            _localizer = localizer;

            _mapper = mapper;
            _excelService = excelService;
            _sortService = sortService;
            _mongoDb = mongoDb;
            _reportService = reportService;
            _filterFactory = filterFactory;
            _reportFactory = reportFactory;
            _linqListHelper = linqListHelper;
            _requestContext = requestContext;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
        }

        #region List

        public async Task<PlayerGameLogResponse> GetListAsync(QueryPlayerGameLog query)
        {
            var filter = _filterFactory.CreateEndTimeNoLimit(query);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private List<ApiResponse.PlayerGameLog> ConvertToApiModel(IEnumerable<PlayerGameLog> list)
        {
            var result = list.Select(r => new ApiResponse.PlayerGameLog
            {
                AgentId = r.AgentId,
                ClientUid = r.ClientUid.ToString(),
                Nickname = r.Nickname,
                AgentName = r.AgentName,
                Uid = r.Uid,
                Contribution = r.Contribution,
                GoldAdd = r.GoldAdd,
                IsGoldAddPositive = r.GoldAdd >= 0,
                AF = r.AF,
                RoundIdCount = r.RoundIdCount,
                ServerId1Count = r.ServerId1Count,
                ServerId2Count = r.ServerId2Count,
                ServerId3Count = r.ServerId3Count,
                ServerId4Count = r.ServerId4Count,
                AgentSplitAllGold = r.AgentSplitAllGold,
                BuyEvGoldCount = r.BuyEvGoldCount,
                BuyEvGold = r.BuyEvGold,
                GoldNew = r.GoldNew,
                Account = r.Account,
                RakeGold = r.RakeGold,
            }).ToList();

            return result;
        }

        /// <summary>
        /// 取得列表與彙總資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private async Task<PlayerGameLogResponse> GenerateListAsync(Filter filter)
        {
            var filterDef = _reportFactory.GetFilterDefinition(filter);

            var collection = _mongoDb.GetCollection<MongoDBEntity.PlayerGameLog>();
            var find = collection.Find(filterDef);

            if (CanPrePaged(filter))
            {
                var prePagedSorted = _sortService.Sort(find, filter.SortDTO);
                var clientUidList = prePagedSorted.ToListAsync().Result.Select(x => x.ClientUid).Distinct().ToList();
                filterDef &= Builders<Infrastructure.Entities.MongoDB.PlayerGameLog>.Filter.In(x => x.ClientUid, clientUidList);
            }

            var sum = await SumByClientUid(filterDef);

            var sumQuery = sum.AsQueryable();

            sumQuery = _linqListHelper.Sort(sumQuery, filter.SortDTO);
            sumQuery = _linqListHelper.Page(sumQuery, filter.SortDTO);

            // 計算總筆數
            var totalCount = await find.CountDocumentsAsync();

            // 取得當前區間的彙總
            var summary = await _reportService.GetSummaryAsync(filter);

            // 取得前一個時間區間的彙總
            var previousSummary = await _reportService.GetPreviousSummaryAsync(filter);

            return new PlayerGameLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiModel(sumQuery),
                Summary = base.ConvertToApiSummary(summary, previousSummary),
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };
        }

        /// <summary>
        /// 是否預先分頁 (如果排序欄位是 agent_name, client_uid, nickname, 就可以先排序分頁過濾用戶減少需要計算的資料量)
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        private static bool CanPrePaged(Filter filter)
        {
            var canPrePagedSort = new List<string> { "AgentName", "ClientUid", "Nickname" };
            return (filter.SortDTO.Sort != null && canPrePagedSort.Contains(filter.SortDTO.Sort));
        }

        /// <summary>
        /// 加總個別 ClientUid 區間內的資料
        /// </summary>
        private async Task<IEnumerable<PlayerGameLog>> SumByClientUid(FilterDefinition<MongoDBEntity.PlayerGameLog> matchFilter)
        {
            var agents = _agentService.GetAgents();

            var pipeline = new EmptyPipelineDefinition<MongoDBEntity.PlayerGameLog>()
              .Match(matchFilter)
              .Group(r => r.ClientUid,
                  g => new
                  {
                      ClientUid = g.Key,
                      AgentId = g.First().AgentId,
                      Uid = g.First().Uid,
                      Nickname = g.Last().Nickname,
                      Account = g.Last().Account,
                      Contribution = g.Sum(y => y.Contribution),
                      GoldAdd = g.Sum(y => y.GoldAdd),
                      AF = g.Sum(y => y.AF),
                      RoundIdCount = g.Sum(y => y.RoundIdCount),
                      ServerId1Count = g.Sum(y => y.ServerId1Count),
                      ServerId2Count = g.Sum(y => y.ServerId2Count),
                      ServerId3Count = g.Sum(y => y.ServerId3Count),
                      ServerId4Count = g.Sum(y => y.ServerId4Count),
                      AgentSplitAllGold = g.Sum(y => y.AgentSplitGold),
                      BuyEvGoldCount = g.Sum(y => y.BuyEvGoldCount),
                      BuyEvGold = g.Sum(y => y.BuyEvGold),
                      GoldNew = g.OrderByDescending(z => z.EndDateTime).FirstOrDefault().GoldNew,
                      RakeGold = g.Sum(y => y.RakeGold)
                  }
              );

            var collection = _mongoDb.GetCollection<MongoDBEntity.PlayerGameLog>();
            var result = await collection.Aggregate(pipeline).ToListAsync();

            // 金額欄位統一在這裡除以 10000
            var final = result.Select(x => new PlayerGameLog
            {
                ClientUid = x.ClientUid.ToString(),
                AgentId = x.AgentId,
                AgentName = agents.FirstOrDefault(a => a.Id == x.AgentId)?.AgentName ?? "",
                Uid = x.Uid,
                Nickname = x.Nickname,
                Account = x.Account,
                Contribution = Formatter.GetAmountValue(x.Contribution),
                GoldAdd = Formatter.GetAmountValue(x.GoldAdd),
                AF = x.AF,
                RoundIdCount = x.RoundIdCount,
                ServerId1Count = x.ServerId1Count,
                ServerId2Count = x.ServerId2Count,
                ServerId3Count = x.ServerId3Count,
                ServerId4Count = x.ServerId4Count,
                AgentSplitAllGold = Formatter.GetAmountValue(x.AgentSplitAllGold),
                BuyEvGoldCount = x.BuyEvGoldCount,
                BuyEvGold = Formatter.GetAmountValue(x.BuyEvGold),
                GoldNew = Formatter.GetAmountValue(x.GoldNew),
                RakeGold = Formatter.GetAmountValue(x.RakeGold)
            });

            return final;
        }

        #endregion List

        #region Excel

        /// <summary>
        /// 取得列表的 excel 資料  (V2)
        /// </summary>
        /// <param name="queryExcel"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(QueryPlayerGameLogExcel queryExcel)
        {
            var token = _requestContext.CancellationToken;
            token.ThrowIfCancellationRequested();

            var filter = _filterFactory.CreateEndTimeNoLimit(queryExcel);
            
            await GetExcelData(queryExcel, filter, token);

            return _excelService.GetExcelStream();
        }

        private async Task<List<PlayerGameLog>> GetExcelData(QueryPlayerGameLogExcel queryExcel, Filter filter, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            var filterDef = _reportFactory.GetFilterDefinition(filter);
            var query = await SumByClientUid(filterDef);

            var sumQuery = query.AsQueryable();

            sumQuery = _linqListHelper.Sort(sumQuery, filter.SortDTO);

            int count = sumQuery.Count();
            if (count > MaxExportRows)
                throw new BadRequestException(_localizer["excel_export_row_limit_exceeded", MaxExportRows]);

            int sheetCount = (int)Math.Ceiling(count / (double)MaxRowsPerSheet);
            var sortedQuery = sumQuery.OrderBy(x => x.ClientUid);
            for (int i = 0; i < sheetCount; i++)
            {
                var pageData = sortedQuery
                    .Skip(i * MaxRowsPerSheet)
                    .Take(MaxRowsPerSheet)
                    .ToList();

                if (pageData.Any())
                {
                    _excelService.AddSheet(queryExcel, pageData, CreateSheetName(i));
                }
            }

            return sumQuery.ToList();
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";
        #endregion Excel

        #region PDF

        /// <summary>
        /// 取得PDF檔案
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<byte[]> GetPDFAsync(QueryPlayerGameLogPDF query)
        {
            var model = new PlayerGameLogPDF();

            if (query.ClientUid == null)
                throw new BadRequestException(_localizer["ClientUid is required"]);

            model.Id = query.ClientUid.Value.ToString();
            model.DownloadDate = DateTime.Now;
            model.Content = await GetPDFContentAsync(query);

            var document = new Poker.CMS.Report.Api.Services.PDFDocument<PlayerGameLogPDF, ApiResponse.PlayerGameLog>(model, _localizer["Player Game Log"], _localizer);

            var pdfBytes = document.GeneratePdf();

            return pdfBytes;
        }

        private async Task<ApiResponse.PlayerGameLog> GetPDFContentAsync(QueryPlayerGameLogPDF query)
        {
            var filter = _mapper.Map<Filter>(query);

            var filterDef = _reportFactory.GetFilterDefinition(filter);
            var data = await SumByClientUid(filterDef);

            var record = ConvertToApiModel(data.ToList()).First();
            return record;
        }

        #endregion PDF

        /// <summary>
        /// 從指定時間更新玩家牌局記錄
        /// </summary>
        /// <param name="startDateTime"></param>
        public async Task UpdateFrom(DateTime startDateTime)
        {
            await _roundSeatLogService.UpdatePlayerGameLogFromDateAsync(startDateTime);
        }

        /// <summary>
        /// 從指定時間更新牌局數
        /// </summary>
        /// <param name="startDateTime"></param>
        public async Task UpdateRoundCountFrom(DateTime startDateTime)
        {
            await _roundSeatLogService.UpdateRoundCountFromDateAsync(startDateTime);
        }

        /// <summary>
        /// 是否需要重新從 round_count 取得資料 (因為不同 ClientUid 可能參與到同一牌局, 因此把多人的 round count 加在一起是不合理的)
        /// 只要是查到個人玩家的資料都回傳 false
        /// </summary>
        /// <returns></returns>
        public bool ResetRoundCount(Filter filter)
        {
            if (filter != null)
                return false;

            if (!string.IsNullOrEmpty(filter.Account))
                return false;

            return true;
        }
    }
}