using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Entities.TexasEarnings;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateAgentProfitService : MigrateDataProviderDefault<AgentEarnings, AgentProfit>, IMigrateAgentProfitService
    {
        private readonly IMigrateDataRepository<AgentEarnings> _repo;
        private readonly IMapper _mapper;
        private readonly IRoundLogRepository _roundLogRepo;
        private readonly IAgentService _agentService;
        private readonly IMongoDbRepository _mongoDb;
        private readonly AppSettings _settings;
        private readonly DateTime _migrationDefaultStartTime;


        public MigrateAgentProfitService(
            IMigrateDataRepository<AgentEarnings> repo,
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IRoundLogRepository roundLogRepo,
            IAgentService agentService,
            IOptions<AppSettings> settings
            ) : base(repo, mapper, settings, mongoDb)
        {
            _mapper = mapper;
            _repo = repo;
            _roundLogRepo = roundLogRepo;
            _agentService = agentService;
            _mongoDb = mongoDb;
            _settings = settings.Value;
            _migrationDefaultStartTime = ((QueryDateMode)Enum.Parse(typeof(QueryDateMode), settings.Value.Migration.DefaultStartTime)).GetStartTime();
        }

        /// <summary>
        /// Get the start id for migration
        /// </summary>
        /// <returns></returns>
        public override async Task<long> GetStartIdAsync()
        {
            var query = _mongoDb.GetCollection<AgentProfit>()
                                .AsQueryable()
                                .Where(x => x.RecordType == RecordType.Original);

            if (!query.Any() || query == null)
                return await _repo.GetStartIdAsync(_migrationDefaultStartTime);

            var startId = query.Max(x => x.Pk);
            return ++startId;
        }


        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<AgentProfit>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<List<AgentProfit>>(data);
            await SetMigrateExtraInfo(result);

            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<AgentProfit> data)
        {
            var roundIds = data.Select(x => x.RoundId).Distinct().ToList();
            var rounds = _roundLogRepo.GetList(roundIds);
            var agents = _agentService.GetAgents();

            foreach (var row in data)
            {
                var agent = agents.First(x => x.Id == row.AgentId);
                var round = rounds.FirstOrDefault(x => x.RoundId == row.RoundId);

                row.AgentName = agent.AgentName;
                row.AgentCompanyName = agent.CompanyName;
                row.GaId = agent.GaId;
                row.GaName = agent.GaName;
                row.GaCompanyName = agent.GaCompanyName;

                var baseAmount = (long)Math.Floor(row.RakeGoldExcludingHostShare * (row.AgentContributionSplit / 10000m));
                row.AgentSplitGold = (long)Math.Floor(baseAmount * (row.AgentSplit / 10000m));
                row.GaSplitGold = (long)Math.Floor(baseAmount * (row.GaSplit / 10000m));
                row.GameSplitGold = baseAmount - row.AgentSplitGold - row.GaSplitGold;

                if (round != null)
                {
                    row.SeaType = (Common.Enums.SeaType?)round.SeaType;
                    row.TableType = round.IsPublic;
                }
            }
        }

        public async Task MigrateRoundErrorList(long startId, DateTime endTime)
        {
            var collection = _mongoDb.GetCollection<AgentProfit>();

            var filter = Builders<AgentProfit>.Filter.Gte(x => x.Pk, startId) &
                 Builders<AgentProfit>.Filter.Lte(x => x.CreateTime, endTime);

            var data = await collection.Find(filter).ToListAsync();

            var rounds = data.GroupBy(x => x.RoundId);

            var errorRecords = new List<AgentProfit>();

            foreach (var roundGroup in rounds)
            {
                var first = roundGroup.First();
                var totalGold = first.RakeGoldExcludingHostShare;
                var totalAgent = roundGroup.Sum(x => x.AgentSplitGold);
                var totalGA = roundGroup.Sum(x => x.GaSplitGold);
                var totalGame = roundGroup.Sum(x => x.GameSplitGold);

                var errorAmount = totalGold - totalAgent - totalGA - totalGame;

                if (errorAmount != 0)
                {
                    // 新增-誤差紀錄
                    var errorRecord = new AgentProfit
                    {
                        Pk = first.Pk,
                        RecordType = RecordType.Error,
                        GaId = null,
                        GaName = "--",
                        GaCompanyName = "--",
                        AgentId = null,
                        AgentName = "--",
                        AgentCompanyName = "--",
                        RoundId = first.RoundId,
                        AllRakeGold = first.AllRakeGold,
                        MasterSplit = first.MasterSplit,
                        MasterSplitGold = first.MasterSplitGold,
                        RakeGoldExcludingHostShare = first.RakeGoldExcludingHostShare,
                        AgentContributionSplit = 0,
                        GameSplit = 0,
                        GameSplitGold = errorAmount,
                        AgentSplit = 0,
                        AgentSplitGold = 0,
                        GaSplit = 0,
                        GaSplitGold = 0,
                        GoldType = first.GoldType,
                        ServerId = first.ServerId,
                        SeaType = first.SeaType,
                        TableId = first.TableId,
                        TableType = first.TableType,
                        CreateTime = first.CreateTime
                    };

                    errorRecords.Add(errorRecord);
                }
            }

            if (errorRecords.Any())
            {
                var options = new InsertManyOptions { IsOrdered = false };
                await collection.InsertManyAsync(errorRecords, options);
            }
        }
    }
}
