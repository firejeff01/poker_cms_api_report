using AutoMapper;
using Microsoft.Extensions.Options;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;
using DepositLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.DepositLog;
using Entity = Poker.CMS.Report.Infrastructure.Entities.TexasSysLog;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateDepositLogService : MigrateDataProviderDefault<Entity.DepositLog, DepositLog>
    {
        private readonly IMigrateDataRepository<Entity.DepositLog> _repo;
        private readonly IMapper _mapper;
        private readonly IAgentService _agentService;
        private readonly IAccountRepository _accountRepo;

        public MigrateDepositLogService(
            IMigrateDataRepository<Entity.DepositLog> repo,
            IOptions<AppSettings> settings,
            IMongoDbRepository mongoDb,
            IMapper mapper,
            IAgentService agentService,
            IAccountRepository accountRepo)
            : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _mapper = mapper;
            _agentService = agentService;
            _accountRepo = accountRepo;
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<DepositLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<IEnumerable<DepositLog>>(data);

            SetMigrateExtraInfo(result);
            return result;
        }

        /// <summary>
        /// 組合 migration 資料的欄位
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public IEnumerable<DepositLog> SetMigrateExtraInfo(IEnumerable<DepositLog> data)
        {
            var agents = _agentService.GetAgents();

            var accounts = _accountRepo.GetList();

            foreach (var item in data)
            {
                var agent = agents.FirstOrDefault(x => x.Id == item.AgentId);

                if (item.Uid != -1)
                {
                    var account = accounts.FirstOrDefault(x => x.Uid == item.Uid);
                    item.ClientUid = account?.ClientUid;
                    item.Account = account?.ClientAccount;
                }

                item.GaId = agent?.GaId ?? 0;
            }
            return data;
        }
    }
}