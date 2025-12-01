using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateProfitLogFromGoldLogService : MigrateDataProviderDefault<Entity.TexasSysLog.GoldLog, ProfitLog>
    {
        private readonly IMigrateDataRepository<Entity.TexasSysLog.GoldLog> _repo;
        private readonly IGoldLogRepository _goldLogRepo;
        private readonly IAccountRepository _accountRepo;
        private readonly IAgentService _agentService;
        private readonly IMapper _mapper;
        private readonly IMongoDbRepository _mongoDb;
        private readonly DateTime _migrationDefaultStartTime;

        public MigrateProfitLogFromGoldLogService(
            IMigrateDataRepository<Entity.TexasSysLog.GoldLog> repo,
            IMapper mapper,
            IOptions<AppSettings> settings,
            IGoldLogRepository goldLogRepo,
            IAccountRepository accountRepo,
            IAgentService agentService,
            IMongoDbRepository mongoDb
        ) : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _goldLogRepo = goldLogRepo;
            _accountRepo = accountRepo;
            _agentService = agentService;
            _mapper = mapper;
            _mongoDb = mongoDb;
            _migrationDefaultStartTime = ((QueryDateMode)Enum.Parse(typeof(QueryDateMode), settings.Value.Migration.DefaultStartTime)).GetStartTime();
        }

        public override async Task<long> GetStartIdAsync()
        {
            var collection = _mongoDb.GetCollection<ProfitLog>();

            var pipeline = new[]
            {
                new BsonDocument("$match", new BsonDocument("cause",
                    new BsonDocument("$in", new BsonArray
                        {
                            (int)GoldCause.Deposit,
                            (int)GoldCause.Withdrawal,
                            (int)GoldCause.WithdrawalByMaster
                        })
                )),
                new BsonDocument("$sort", new BsonDocument("pk", -1)),
                new BsonDocument("$limit", 1)
            };

            var result = collection.Aggregate<BsonDocument>(pipeline);

            var document = await result.FirstOrDefaultAsync();

            if (document == null)
                return await _goldLogRepo.GetStartIdForProfitLogAsync(_migrationDefaultStartTime);

            long startId = (long)(document["pk"] ?? 0);

            startId++;
            return startId;
        }

        public override async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            return await _goldLogRepo.CountForProfitLogAsync(startId, endTime);
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<ProfitLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _goldLogRepo.GetListForProfitLogAsync(startId, batchSize, endTime);
            var result = _mapper.Map<IEnumerable<ProfitLog>>(data);
            await SetMigrateExtraInfo(result);

            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<ProfitLog> data)
        {
            var agents = _agentService.GetAgents();
            var accounts = _accountRepo.GetList();

            foreach (var row in data)
            {
                var agent = agents.FirstOrDefault(x => x.Id == row.AgentId);
                var account = accounts.FirstOrDefault(x => x.Uid == row.Uid);
                row.AgentName = agent?.AgentName ?? "";
                row.Account = account?.ClientAccount ?? "";
            }
        }
    }
}
