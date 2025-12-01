using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Helpers.Interface;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class ReportService<TDbModel, TSummaryDbModel, TFilter, TSummaryData>
        : BaseReportListService<TDbModel, TFilter>,
          IReportService<TDbModel, TSummaryDbModel, TFilter, TSummaryData>
        where TDbModel : class, IReportId
        where TFilter : class, IReportFilter, ISummaryFilter, new()
        where TSummaryDbModel : class, ISummaryDbModel, new()
        where TSummaryData : class
    {
        private readonly IReportFactory<TDbModel, TFilter, TSummaryData> _reportFactory;
        private readonly IMapper _mapper;
        private readonly IAgentService _agentService;

        public ReportService(
            IReportFactory<TDbModel, TFilter, TSummaryData> reportFactory,
            IMongoDbRepository mongoRepo,
            IMongoQueryHelper<TDbModel> sortService,
            IMapper mapper,
            IAgentService agentService)
            : base(mongoRepo, sortService)
        {
            _reportFactory = reportFactory;
            _mapper = mapper;
            _agentService = agentService;
        }

        public async Task<(IEnumerable<TDbModel> list, long totalCount)> GetListAsync(TFilter queryFilter)
        {
            var filterDefinition = _reportFactory.GetFilterDefinition(queryFilter);
            return await GetListInternalAsync(queryFilter, filterDefinition);
        }

        public async Task<long> GetCountAsync(TFilter queryFilter)
        {
            var collection = _mongoRepo.GetCollection<TDbModel>();
            var filterDefinition = _reportFactory.GetFilterDefinition(queryFilter);
            var find = collection.Find(filterDefinition);
            var totalCount = await find.CountDocumentsAsync();
            return totalCount;
        }

        public async Task<IEnumerable<TDbModel>> GetListNoPageAsync(TFilter queryFilter)
        {
            // 這邊和基底內部做法相似，只是不用 Count，也不用分頁
            var collection = _mongoRepo.GetCollection<TDbModel>();
            var filterDefinition = _reportFactory.GetFilterDefinition(queryFilter);
            var find = collection.Find(filterDefinition);

            var sorted = _sortService.Sort(find, queryFilter.SortDTO);
            var projected = sorted.Project<TDbModel>(
                Builders<TDbModel>.Projection.Expression(x => x));
            return await projected.ToListAsync();
        }

        /// <summary>
        /// 取得單筆資料
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<TDbModel> GetRecordAsync(string id)
        {
            var collection = _mongoRepo.GetCollection<TDbModel>();
            var filterBuilder = Builders<TDbModel>.Filter;
            var filters = filterBuilder.Eq(x => x.Id, new MongoDB.Bson.ObjectId(id));
            var find = collection.Find(filters);
            return await find.FirstOrDefaultAsync();
        }

        /// <summary>
        /// 從 mongo db 取得彙總資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<TSummaryDbModel?> GetSummaryFromCacheAsync(ISummaryFilter filter)
        {
            var collection = _mongoRepo.GetCollection<TSummaryDbModel>();

            var startTime = filter.StartDateTime;
            var endTime = filter.EndDateTime;

            if (filter.DateMode != null)
            {
                var mode = filter.DateMode.Value;
                var (start, end) = mode.GetTimeDuration();
                startTime = start;
                endTime = end;
            }

            var filterBuilder = Builders<TSummaryDbModel>.Filter;
            var filters = filterBuilder.Eq(x => x.StartDateTime, startTime) &
                          filterBuilder.Eq(x => x.EndDateTime, endTime);

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }
            else if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);
                filters &= filterBuilder.Eq(x => x.AgentId, null);
            }
            else
            {
                // 查全部
                filters &= filterBuilder.Eq(x => x.AgentId, null);
                filters &= filterBuilder.Eq(x => x.GaId, null);
            }

            var find = collection.Find(filters);

            var projected = find.Project<TSummaryDbModel>(Builders<TSummaryDbModel>.Projection.Expression(x => x));

            var result = await projected.FirstOrDefaultAsync();

            return result;
        }

        /// <summary>
        /// 用目前的 Filter 取得上一個時間區間的 Filter, 例如本日的 Filter 取得昨日的 Filter, 並保留其他查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public TFilter GetPreviousFilter(TFilter filter)
        {
            var previousFilter = _mapper.Map<TFilter>(filter);
            var perviousMode = ((ISummaryFilter)filter).DateMode.Value.GetPrevious();
            var (start, end) = perviousMode.GetTimeDuration();

            ((ISummaryFilter)previousFilter).DateMode = perviousMode;
            ((ISummaryFilter)previousFilter).StartDateTime = start;
            ((ISummaryFilter)previousFilter).EndDateTime = end;
            return previousFilter;
        }

        /// <summary>
        /// 取得彙總資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<TSummaryDbModel> GetSummaryAsync(TFilter filter)
        {
            TSummaryDbModel? summary = null;

            if (_reportFactory.CanRetrieveSummaryFromMongoDB(filter))
            {
                summary = await GetSummaryFromCacheAsync(filter);

                if (summary != null)
                    return summary;
            }

            var summaryData = await _reportFactory.GetAggregatedSummaryAsync(filter);

            summary = _mapper.Map<TSummaryDbModel>(summaryData);

            return summary;
        }

        /// <summary>
        /// 取得前一個區間的彙總資料
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<TSummaryDbModel> GetPreviousSummaryAsync(TFilter filter)
        {
            // 如果沒有日期模式，則不處理前一個區間
            if (((ISummaryFilter)filter).DateMode == null)
                return new TSummaryDbModel();

            var previousFilter = GetPreviousFilter(filter);
            return await GetSummaryAsync(previousFilter);
        }

        #region UpdateSummary

        /// <summary>
        /// 更新即時彙總寫入DB
        /// </summary>
        /// <returns></returns>
        public async Task MigrateRealtimeSummaryAsync()
        {
            var now = DateTime.Now;
            var agents = _agentService.GetAgents();
            var gaList = new HashSet<int>();
            foreach (var agent in agents)
            {
                gaList.Add(agent.GaId);
                await WriteDbAsync(now, QueryDateMode.Today, agent);
                await WriteDbAsync(now, QueryDateMode.ThisWeek, agent);
                await WriteDbAsync(now, QueryDateMode.ThisMonth, agent);
            }

            foreach (var ga in gaList)
            {
                await WriteDbAsync(now, QueryDateMode.Today, gaId: ga);
                await WriteDbAsync(now, QueryDateMode.ThisWeek, gaId: ga);
                await WriteDbAsync(now, QueryDateMode.ThisMonth, gaId: ga);
            }

            await WriteDbAsync(now, QueryDateMode.Today);
            await WriteDbAsync(now, QueryDateMode.ThisWeek);
            await WriteDbAsync(now, QueryDateMode.ThisMonth);
        }

        /// <summary>
        /// 更新彙總寫入DB
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        public async Task UpsertAsync(QueryDateMode mode)
        {
            var now = DateTime.Now;
            var agents = _agentService.GetAgents();

            foreach (var agent in agents)
            {
                await WriteDbAsync(now, mode, agent);
            }

            var gaList = _agentService.GetGAs();

            foreach (var ga in gaList)
            {
                await WriteDbAsync(now, mode, gaId: ga.Id);
            }

            await WriteDbAsync(now, mode);
        }

        /// <summary>
        /// 更新彙總寫入DB
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="agent"></param>
        /// <param name="gaId"></param>
        /// <returns></returns>
        private async Task WriteDbAsync(DateTime updateTime, QueryDateMode mode, Agent? agent = null, int? gaId = null)
        {
            var summary = await GetAggregatedSummaryByQueryAsync(mode, agent, gaId);
            if (summary == null)
                return;

            var startTime = mode.GetStartTime();
            var endTime = mode.GetEndTime();

            var id = string.Empty;

            if (gaId != null)
            {
                id += $"_g{gaId}";
            }

            if (agent != null)
            {
                id += $"_a{agent.Id}";
            }

            id += $"_{startTime.ToString("yyyy-MM-dd HH:mm:ss")}_{endTime.ToString("yyyy-MM-dd HH:mm:ss")}";

            var dbSummary = _mapper.Map<TSummaryDbModel>(summary);
            dbSummary.Id = id;
            dbSummary.StartDateTime = startTime;
            dbSummary.EndDateTime = endTime;
            dbSummary.GaId = agent == null ? gaId : agent?.GaId;
            dbSummary.AgentId = agent?.Id;
            dbSummary.UpdateTime = updateTime;
            dbSummary.DateMode = mode.GetDescription();

            var collection = _mongoRepo.GetCollection<TSummaryDbModel>();
            var filterDefinition = Builders<TSummaryDbModel>.Filter.Eq(x => x.Id, dbSummary.Id);
            await collection.DeleteOneAsync(filterDefinition);
            await collection.InsertOneAsync(dbSummary);
        }

        /// <summary>
        /// (只有更新 mongoDB 才有用到)根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="agent"></param>
        /// <param name="gaId"></param>
        /// <returns></returns>
        public async Task<TSummaryData> GetAggregatedSummaryByQueryAsync(
            QueryDateMode mode,
            Models.Agent?
            agent = null,
            int? gaId = null)
        {
            var (start, end) = mode.GetTimeDuration();
            var filter = new TFilter();

            ((ISummaryFilter)filter).StartDateTime = start;
            ((ISummaryFilter)filter).EndDateTime = end;

            if (agent != null)
            {
                filter.AgentId = agent.Id;
                filter.GaId = agent.GaId;
            }
            if (gaId != null)
            {
                filter.GaId = gaId;
            }

            return await _reportFactory.GetAggregatedSummaryAsync(filter);
        }

        #endregion UpdateSummary
    }
}