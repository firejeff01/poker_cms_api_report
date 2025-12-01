using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSysLog.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities.TexasSysLog;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateHostProfitLogService : MigrateDataProviderDefault<Entity.GoldLog, HostProfitLog>
    {
        private readonly IMigrateDataRepository<Entity.GoldLog> _repo;
        private readonly IGoldLogRepository _goldRepo;
        private readonly IAgentService _agentService;
        private readonly IAccountRepository _accountRepo;
        private readonly IGameRepository _gameRepo;
        private readonly IPrivateRoundLogRepository _privateRndRepo;
        private readonly IMapper _mapper;
        private readonly IMongoDbRepository _mongoDb;
        private readonly DateTime _migrationDefaultStartTime;

        public MigrateHostProfitLogService(
            IMigrateDataRepository<Entity.GoldLog> repo,
            IGoldLogRepository goldRepo,
            IAgentService agentService,
            IAccountRepository accountRepo,
            IGameRepository gameRepo,
            IPrivateRoundLogRepository privateRndRepo,
            IMapper mapper,
            IOptions<AppSettings> settings,
            IMongoDbRepository mongoDb
        ) : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _goldRepo = goldRepo;
            _agentService = agentService;
            _accountRepo = accountRepo;
            _gameRepo = gameRepo;
            _privateRndRepo = privateRndRepo;
            _mapper = mapper;
            _mongoDb = mongoDb;
            _migrationDefaultStartTime = ((QueryDateMode)Enum.Parse(typeof(QueryDateMode), settings.Value.Migration.DefaultStartTime)).GetStartTime();
        }

        public override async Task<long> GetStartIdAsync()
        {
            var collection = _mongoDb.GetCollection<HostProfitLog>();

            var pipeline = new[]
            {
                new BsonDocument("$sort", new BsonDocument("pk", -1)),
                new BsonDocument("$limit", 1)
            };

            var result = collection.Aggregate<BsonDocument>(pipeline);

            var document = await result.FirstOrDefaultAsync();

            if (document == null)
                return await _goldRepo.GetStartIdForHostProfitLogAsync(_migrationDefaultStartTime);

            long startId = (long)(document["pk"] ?? 0);

            startId++;
            return startId;
        }

        public override async Task<int> GetTotalCountAsync(long startId, DateTime endTime)
        {
            return await _goldRepo.CountForHostProfitLogAsync(startId, endTime);
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<HostProfitLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _goldRepo.GetListForHostProfitLogAsync(startId, batchSize, endTime);
            var result = _mapper.Map<IEnumerable<HostProfitLog>>(data);
            await SetMigrateExtraInfo(result);

            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<HostProfitLog> data)
        {
            var rndIDs = data.Select(r => r.RoundId).ToHashSet().ToList();
            var rounds = _privateRndRepo.GetListByRoundId(rndIDs);
            var agents = _agentService.GetAgents();
            var accounts = _accountRepo.GetList();
            var games = _gameRepo.GetList();
            

            foreach (var row in data)
            {
                var round = rounds.FirstOrDefault(x => x.RoundId == row.RoundId);
                var agent = agents.FirstOrDefault(x => x.Id == row.AgentId);
                var account = accounts.FirstOrDefault(x => x.Uid == row.Uid);
                var game = games.FirstOrDefault(x => x.ServerId == row.ServerId);
                row.TableId = round?.TableId;
                row.Rake = round?.MasterSplit;
                row.RakeGold = round?.RakeGold ?? 0;
                row.AgentName = agent?.AgentName;
                row.Account = account?.ClientAccount;
                row.Nickname = account?.Nickname;
                row.GameNickname = game?.ServerNickname;
            }
        }
    }
}
