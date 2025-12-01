using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public abstract class MigrateDashboardBaseService<T> where T : class
    {
        protected readonly IMongoDbRepository _mongoDb;
        protected readonly IMapper _mapper;
        protected readonly IAgentService _agentService;

        protected MigrateDashboardBaseService(
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IAgentService agentService)
        {
            _mongoDb = mongoDb;
            _mapper = mapper;
            _agentService = agentService;
        }

        /// <summary>
        /// 更新即時彙總寫入DB
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        protected async Task MigrateRealtimeSummaryAsync()
        {
            var now = DateTime.Now;
            var agents = _agentService.GetAgents();
            var gaList = new HashSet<int>();
            foreach (var agent in agents)
            {
                gaList.Add(agent.GaId);
                await WriteDbAsync(now, QueryDateMode.Today, agent);
            }

            foreach (var ga in gaList)
            {
                await WriteDbAsync(now, QueryDateMode.Today, gaId: ga);
            }

            await WriteDbAsync(now, QueryDateMode.Today);
        }

        /// <summary>
        /// 更新彙總寫入DB
        /// </summary>
        /// <param name="mode"></param>
        /// <returns></returns>
        protected async Task UpsertAsync()
        {
            var now = DateTime.Now;
            var agents = _agentService.GetAgents();

            foreach (var agent in agents)
            {
                await WriteDbAsync(now, QueryDateMode.Yesterday, agent);
            }

            var gaList = _agentService.GetGAs();

            foreach (var ga in gaList)
            {
                await WriteDbAsync(now, QueryDateMode.Yesterday, gaId: ga.Id);
            }

            await WriteDbAsync(now, QueryDateMode.Yesterday);
        }

        /// <summary>
        /// 更新彙總寫入DB
        /// </summary>
        /// <param name="updateTime"></param>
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
                id += $"_g{gaId}";

            if (agent != null)
                id += $"_a{agent.Id}";

            id += $"_{startTime:yyyy-MM-dd HH:mm:ss}_{endTime:yyyy-MM-dd HH:mm:ss}";

            var dbSummary = _mapper.Map<T>(summary);
            dbSummary.GetType().GetProperty("Id")?.SetValue(dbSummary, id);
            dbSummary.GetType().GetProperty("StartDateTime")?.SetValue(dbSummary, startTime);
            dbSummary.GetType().GetProperty("EndDateTime")?.SetValue(dbSummary, endTime);
            dbSummary.GetType().GetProperty("GaId")?.SetValue(dbSummary, agent == null ? gaId : agent?.GaId);
            dbSummary.GetType().GetProperty("AgentId")?.SetValue(dbSummary, agent?.Id);
            dbSummary.GetType().GetProperty("UpdateTime")?.SetValue(dbSummary, updateTime);
            dbSummary.GetType().GetProperty("DateMode")?.SetValue(dbSummary, mode.GetDescription());

            var collection = _mongoDb.GetCollection<T>();
            var filterDefinition = Builders<T>.Filter.Eq("Id", id);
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
        protected abstract Task<object> GetAggregatedSummaryByQueryAsync(QueryDateMode mode, Models.Agent? agent = null, int? gaId = null);
    }
}
