using AutoMapper;
using Microsoft.Extensions.Options;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Entities.Texas;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateEVCashoutLogOldService : MigrateDataProviderDefault<EVLog, EVCashoutLog>
    {
        private readonly IMigrateDataRepository<EVLog> _repo;
        private readonly IAgentService _agentService;
        private readonly IAccountRepository _accountRepo;
        private readonly IMapper _mapper;
        private readonly IMongoDbRepository _mongoDb;

        public MigrateEVCashoutLogOldService(
            IMigrateDataRepository<EVLog> repo,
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
            _mongoDb = mongoDb;
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<EVCashoutLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<IEnumerable<EVCashoutLog>>(data);
            await SetMigrateExtraInfo(result);

            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<EVCashoutLog> data)
        {
            var agents = _agentService.GetAgents();
            var accounts = _accountRepo.GetList();

            foreach (var row in data)
            {
                var agent = agents.FirstOrDefault(x => x.Id == row.AgentId);
                var account = accounts.FirstOrDefault(x => x.Uid == row.Uid);
                row.AgentName = agent?.AgentName ?? "";
                row.Nickname = account?.Nickname ?? "";
                row.Account = account?.ClientAccount ?? "";
                row.ClientUid = account?.ClientUid ?? 0;
            }
        }
    }
}
