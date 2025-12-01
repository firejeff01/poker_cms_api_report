using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Entities.TexasEarnings;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateEVEarningsService : MigrateDataProviderDefault<SystemEVEarnings, EvEarning>
    {
        private readonly IMigrateDataRepository<SystemEVEarnings> _repo;
        private readonly IMapper _mapper;
        private readonly IRoundLogRepository _roundLogRepo;
        private readonly IAccountRepository _accountRepo;
        private readonly IAgentService _agentService;

        public MigrateEVEarningsService(
            IMigrateDataRepository<SystemEVEarnings> repo,
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IRoundLogRepository roundLogRepo,
            IAccountRepository accountRepo,
            IAgentService agentService,
            IOptions<AppSettings> settings
            ) : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _mapper = mapper;
            _roundLogRepo = roundLogRepo;
            _accountRepo = accountRepo;
            _agentService = agentService;
        }

        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<EvEarning>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<List<EvEarning>>(data);
            await SetMigrateExtraInfo(result);

            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<EvEarning> data)
        {
            var roundIds = data.Select(x => x.RoundId).Distinct().ToList();
            var rounds = _roundLogRepo.GetList(roundIds);
            var accounts = _accountRepo.GetList();
            var agents = _agentService.GetAgents();

            foreach (var row in data)
            {
                var agent = agents.First(x => x.Id == row.AgentId);
                var round = rounds.FirstOrDefault(x => x.RoundId == row.RoundId);
                var account = accounts.FirstOrDefault(x => x.Uid == row.Uid);

                row.AgentName = agent.AgentName;
                row.AgentCompanyName = agent.CompanyName;

                row.GaId = agent.GaId;
                row.GaName = agent.GaName;
                row.GaCompanyName = agent.GaCompanyName;

                row.Account = account?.ClientAccount ?? "";

                row.AgentSplitGold = (long)Math.Floor(row.AllGold * row.AgentSplit / 10000m);
                row.GaSplitGold = (long)Math.Floor(row.AllGold * row.GaSplit / 10000m);
                row.GameSplitGold = row.AllGold - (row.AgentSplitGold + row.GaSplitGold);
                row.IncomeType = row.AgentSplitGold >= 0 ? IncomeType.EvIncome : IncomeType.EvCompensation;

                if (round != null)
                {
                    row.SeaType = (Common.Enums.SeaType?)round.SeaType;
                    row.TableType = round.IsPublic;
                }
            }
        }
    }
}
