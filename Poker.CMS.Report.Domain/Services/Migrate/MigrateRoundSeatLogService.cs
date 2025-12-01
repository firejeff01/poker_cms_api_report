using AutoMapper;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;
using Entity = Poker.CMS.Report.Infrastructure.Entities.Texas;
using RoundSeatLog = Poker.CMS.Report.Infrastructure.Entities.MongoDB.RoundSeatLog;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateRoundSeatLogService : MigrateDataProviderDefault<Entity.RoundSeatLog, RoundSeatLog>
    {
        private readonly IMapper _mapper;
        private readonly IMigrateDataRepository<Entity.RoundSeatLog> _repo;
        private readonly IRoundLogRepository _roundLogRepo;
        private readonly IAccountRepository _accountRepo;
        private readonly SnowflakeIdGenerator _idGenerator;

        public MigrateRoundSeatLogService(
            IMigrateDataRepository<Entity.RoundSeatLog> repo,
            IMapper mapper,
            IOptions<AppSettings> settings,
            IMongoDbRepository mongoDb,
            IRoundLogRepository roundLogRepo,
            IAccountRepository accountRepo,
            SnowflakeIdGenerator idGenerator
            ) : base(repo, mapper, settings, mongoDb)
        {
            _mapper = mapper;
            _repo = repo;
            _roundLogRepo = roundLogRepo;
            _accountRepo = accountRepo;
            _idGenerator = idGenerator;
        }

        /// <summary>
        /// Get the list to migrate to MongoDb
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<RoundSeatLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = _mapper.Map<List<RoundSeatLog>>(await _repo.GetListAsync(startId, batchSize, endTime));
            await SetMigrateExtraInfo(data);

            return data;
        }

        private async Task SetMigrateExtraInfo(List<RoundSeatLog> data)
        {
            var accounts = _accountRepo.GetList();
            var rounds = _roundLogRepo.GetList(data.Select(x => x.RoundId).ToList());
            var roundsDict = rounds.ToDictionary(r => r.RoundId);

            // 過濾掉沒有對應 round_id 的資料
            data.RemoveAll(row => !rounds.Any(r => r.RoundId == row.RoundId));

            foreach (var row in data)
            {
                var round = rounds.First(r => r.RoundId == row.RoundId);

                row.RoundRakeGold = round.RakeGold;
                row.BetId = _idGenerator.NextId();
                row.RakeGoldSplit = row.AgentSplitGold + row.GaSplitGold;
                row.EvRevenueSplit = row.GaEvSplitGold + row.AgentEvSplitGold;

                var account = accounts.FirstOrDefault(x => x.ClientUid == row.ClientUid);
                if (account != null)
                {
                    row.Account = account.ClientAccount;
                }
            }
        }
    }
}