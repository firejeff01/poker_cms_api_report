using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.Texas.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateTableProfitLogService : IMigrateTableProfitLogService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IGameRepository _gameRepo;
        private readonly ITableRuleRepository _ruleRepo;

        public MigrateTableProfitLogService(
            IMongoDbRepository mongoDb,
            IGameRepository gameRepo,
            ITableRuleRepository ruleRepo
        )
        {
            _mongoDb = mongoDb;
            _gameRepo = gameRepo;
            _ruleRepo = ruleRepo;
        }

        #region Migrate
        public async Task MigrateAsync(DateTime startDateTime)
        {
            var today = DateTime.Today;
            var diffDays = Math.Abs((today - startDateTime).Days);

            for (var i = 0; i <= diffDays; i++)
            {
                var migrateDate = startDateTime.AddDays(i);
                await UpdateTableProfitLogByDay(migrateDate);
            }
        }

        private async Task UpdateTableProfitLogByDay(DateTime migrateDate)
        {
            var startDateTime = migrateDate.Date;
            var endDateTime = startDateTime.Date.AddDays(1).AddSeconds(-1);
            await AddOrUpdateTableProfitLogByDayAsync(startDateTime, endDateTime);
        }

        private async Task AddOrUpdateTableProfitLogByDayAsync(DateTime startDateTime, DateTime endDateTime)
        {
            var roundCollection = _mongoDb.GetCollection<RoundProfitLog>();
            var tableCollection = _mongoDb.GetCollection<TableProfitLog>();

            var now = DateTime.Now;

            var filterBuilder = Builders<RoundProfitLog>.Filter;
            var filters = filterBuilder.Gte(x => x.RoundEndTime, startDateTime)
                        & filterBuilder.Lte(x => x.RoundEndTime, endDateTime);

            var pipeline = new EmptyPipelineDefinition<RoundProfitLog>()
              .Match(filters)
              .Group(r => new { r.TableId, r.ServerId, r.GaId, r.AgentId, r.RuleId, r.IsPublic, r.SeaType, r.TableCreateTime },
                  g => new TableProfitLog
                  {
                      TableId = g.Key.TableId,
                      ServerId = g.Key.ServerId,
                      GaId = g.Key.GaId,
                      AgentId = g.Key.AgentId,
                      AgentName = g.First().AgentName,
                      RuleId = g.Key.RuleId,
                      IsPublic = g.Key.IsPublic,
                      SeaType = g.Key.SeaType,
                      CreateTime = g.Key.TableCreateTime,
                      RakeGold = g.Sum(s => s.RakeGold),
                      RoundCount = g.Select(s => s.RoundId).Distinct().Count(),
                      PotsAllGold = g.Sum(s => s.PotsAllGold),
                      AgentSplitGold = g.Sum(s => s.AgentSplitGold),
                      UpdateDateTime = now,
                      StartDateTime = startDateTime,
                      EndDateTime = endDateTime,
                  }
              );

            var data = await roundCollection.Aggregate(pipeline).ToListAsync();
            if (data.Count == 0)
                return;

            await SetMigrateExtraInfo(data);

            var oldData = await tableCollection.AsQueryable()
                .Where(x => x.StartDateTime == startDateTime && x.EndDateTime == endDateTime).ToListAsync();

            if (oldData.Any())
            {
                var oldIds = oldData.Select(x => x.Id).ToList();
                await tableCollection.DeleteManyAsync(x => oldIds.Contains(x.Id));
            }

            var options = new InsertManyOptions { IsOrdered = false };

            await tableCollection.InsertManyAsync(data, options);
        }

        private async Task SetMigrateExtraInfo(List<TableProfitLog> data)
        {
            var rules = _ruleRepo.GetList().AsQueryable();
            var games = _gameRepo.GetList();

            foreach (var row in data)
            {
                var rule = rules.First(x => x.ServerId == row.ServerId && x.RuleId == row.RuleId);
                var game = games.First(x => x.ServerId == row.ServerId);
                row.GameNickname = game.ServerNickname;
                row.RuleLv = rule.RuleLv;
                row.MaxPlayer = rule.MaxPlayer;
                row.AnteGold = rule.AnteGold;
                row.SbGold = rule.SbGold;
                row.BbGold = rule.BbGold;
                row.GoldType = rule.GoldType;
                row.MinBuyGold = rule.MinBuyGold;
                row.MaxBuyGold = rule.MaxBuyGold;
                row.Rake = rule.Rake;
                row.MaxRakeGold = rule.MaxRakeGold;
                row.MaxRakeGold4 = rule.MaxRakeGold4;
            }
        }
        #endregion
    }
}
