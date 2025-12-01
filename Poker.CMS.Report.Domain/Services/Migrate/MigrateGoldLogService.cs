using AutoMapper;
using Microsoft.Extensions.Options;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities.TexasSysLog;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateGoldLogService : MigrateDataProviderDefault<Entity.GoldLog, GoldLog>
    {
        private readonly IMigrateDataRepository<Entity.GoldLog> _repo;
        private readonly IAccountRepository _accountRepo;
        private readonly IMapper _mapper;

        private readonly IAgentService _agentService;

        public MigrateGoldLogService(
            IMigrateDataRepository<Entity.GoldLog> repo,
            IMapper mapper,
            IOptions<AppSettings> settings,
            IAgentService agentService,
            IAccountRepository accountRepo,
            IMongoDbRepository mongoDb
        ) : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _agentService = agentService;
            _accountRepo = accountRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<GoldLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<List<GoldLog>>(data);
            SetAgentInfo(ref result);
            SetAccountInfo(ref result);
            return result;
        }

        private void SetAccountInfo(ref List<GoldLog> data)
        {
            var accounts = _accountRepo.GetList();

            foreach (var row in data)
            {
                var account = accounts.First(x => x.Uid == row.Uid);
                row.ClientUid = account.ClientUid;
                row.PlayerNickname = account.Nickname;
                row.Account = account.ClientAccount;
            }
        }

        private void SetAgentInfo(ref List<GoldLog> data)
        {
            var agents = _agentService.GetAgents();
            var GAs = _agentService.GetGAs();

            foreach (var row in data)
            {
                var agent = agents.FirstOrDefault(x => x.Id == row.AgentId);
                if (agent != null)
                {
                    var GA = GAs.FirstOrDefault(x => x.Id == agent.GaId);
                    row.GaId = agent.GaId;
                    row.GaName = GA?.Name ?? string.Empty;
                    row.GaCompanyName = GA?.CompanyName ?? string.Empty;
                    row.AgentName = agent.AgentName;
                    row.CompanyName = agent.CompanyName;
                }
            }
        }
    }
}