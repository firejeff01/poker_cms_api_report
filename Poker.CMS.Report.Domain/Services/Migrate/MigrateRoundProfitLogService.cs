using AutoMapper;
using Microsoft.Extensions.Options;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateRoundProfitLogService : MigrateDataProviderDefault<Entity.TexasEarnings.AgentEarnings, RoundProfitLog>
    {
        private readonly IMigrateDataRepository<Entity.TexasEarnings.AgentEarnings> _repo;
        private readonly IMapper _mapper;
        private readonly IMongoDbRepository _mongoDb;
        private readonly IAgentService _agentService;
        private readonly ITableRuleRepository _ruleRepo;
        private readonly IRoundSeatLogRepository _roundSeatRepo;
        private readonly IRoundLogRepository _roundRepo;

        public MigrateRoundProfitLogService(
            IMigrateDataRepository<Entity.TexasEarnings.AgentEarnings> repo,
            IMapper mapper,
            IMongoDbRepository mongoDb,
            IOptions<AppSettings> settings,
            IAgentService agentService,
            ITableRuleRepository ruleRepo,
            IRoundSeatLogRepository roundSeatRepo,
            IRoundLogRepository roundRepo
        ) : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _mapper = mapper;
            _mongoDb = mongoDb;
            _agentService = agentService;
            _ruleRepo = ruleRepo;
            _roundSeatRepo = roundSeatRepo;
            _roundRepo = roundRepo;
        }

        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<RoundProfitLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<IEnumerable<RoundProfitLog>>(data);            
            await SetMigrateExtraInfo(result);            
            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<RoundProfitLog> data)
        {
            var roundIds = data.Select(p => p.RoundId).Distinct().ToList();
            await SetAgentAndRoundInfo(data, roundIds);
            await SummarizeRoundContributions(data, roundIds);
            await SetRuleLevel(data);
        }

        private async Task SetAgentAndRoundInfo(IEnumerable<RoundProfitLog> data, List<string> roundIds)
        {
            var agents = _agentService.GetAgents();
            var rounds = _roundRepo.GetList(roundIds);

            foreach (var row in data)
            {
                var agent = agents.FirstOrDefault(x => x.Id == row.AgentId);
                var round = rounds.FirstOrDefault(x => x.TableId == row.TableId && x.ServerId == row.ServerId && x.RoundId == row.RoundId);
                row.AgentName = agent?.AgentName;
                row.RuleId = round?.RuleId ?? 0;
                row.IsPublic = round?.IsPublic ?? 0;
                row.SeaType = round?.SeaType ?? 0;
                row.TableCreateTime = round?.TableCreateTime ?? DateTime.MinValue;
            }
        }

        private async Task SummarizeRoundContributions(IEnumerable<RoundProfitLog> data, List<string> roundIds)
        {
            var roundSeatLogs = await _roundSeatRepo.GetListByRoundIdAsync(roundIds);

            var contributions = roundSeatLogs
                .ToLookup(
                    s => new { s.TableId, s.ServerId, s.RoundId, s.GaId, s.AgentId, s.RoundEndTime },
                    s => s.Contribution
                );

            data.ToList().ForEach(row =>
            {
                var key = new { row.TableId, ServerId = (short)row.ServerId, row.RoundId, row.GaId, row.AgentId, row.RoundEndTime };

                row.PotsAllGold = contributions[key].Sum();
            });
        }

        private async Task SetRuleLevel(IEnumerable<RoundProfitLog> data)
        {
            var rules = _ruleRepo.GetList();

            foreach (var row in data)
            {
                var rule = rules.FirstOrDefault(x => x.ServerId == row.ServerId && x.RuleId == row.RuleId);
                row.RuleLv = rule?.RuleLv ?? 0;
            }
        }
    }
}
