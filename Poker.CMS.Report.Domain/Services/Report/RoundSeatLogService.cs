using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Helpers.CardHand.Interfaces;
using Poker.CMS.Report.Domain.DTOs.RoundSeatLog;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.RoundSeatLog.Filter;
using HourlyFilter = Poker.CMS.Report.Domain.DTOs.RoundHourlySummary.Filter;
using PlayerGameLog_Filter = Poker.CMS.Report.Domain.DTOs.PlayerGameLog.Filter;
using User = Poker.CMS.Report.Domain.Models.User;

namespace Poker.CMS.Report.Domain.Services.Report
{
    /// <summary>
    /// Round Seat Log Service
    /// </summary>
    /// <param name="repo"></param>
    /// <param name="mongoDb"></param>
    /// <param name="accountRepo"></param>
    /// <param name="mapper"></param>
    /// <param name="agentService"></param>
    /// <param name="user"></param>
    /// <param name="roundLogRepo"></param>
    /// <param name="listService"></param>
    public class RoundSeatLogService : IReportFactory<RoundSeatLog, Filter, SummaryData>, IRoundSeatLogService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IAgentService _agentService;
        private readonly User _user;
        private readonly IPlayerGameLogSummaryService _playerGameLogSummaryService;
        private readonly IMapper _mapper;
        private readonly ICardHandClassifier _cardClassifier;

        public RoundSeatLogService(
            IMongoDbRepository mongoDb,
            IAgentService agentService,
            ICurrentUserService currentUserService,
            IPlayerGameLogSummaryService playerGameLogSummaryService,
            IMapper mapper,
            ICardHandClassifier cardClassifier
            )
        {
            _mongoDb = mongoDb;
            _agentService = agentService;
            _user = currentUserService.User;
            _playerGameLogSummaryService = playerGameLogSummaryService;
            _mapper = mapper;
            _cardClassifier = cardClassifier;
        }

        #region List

        /// <summary>
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var options = new AggregateOptions { AllowDiskUse = true };

            if (CanRetrieveSummaryFromPlayerGameLog(filter))
            {
                var playerFilter = _mapper.Map<PlayerGameLog_Filter>(filter);
                return await _playerGameLogSummaryService.GetAggregatedSummaryAsync(playerFilter);
            }
            else
            {
                var collectionR = _mongoDb.GetCollection<RoundSeatLog>();
                var matchFilter = GetFilterDefinition(filter);

                var find = await collectionR.FindAsync(matchFilter);
                if (!await find.AnyAsync())
                {
                    return new SummaryData();
                }

                var playerCountResult = await collectionR.Aggregate()
                                            .Match(matchFilter)
                                            .Group(x => x.ClientUid, g => new { _id = g.Key })
                                            .Count()
                                            .FirstOrDefaultAsync();

                var playerCount = playerCountResult?.Count ?? 0;

                var roundCountResult = await collectionR.Aggregate()
                                            .Match(matchFilter)
                                            .Group(x => x.RoundId, g => new { _id = g.Key })
                                            .Count()
                                            .FirstOrDefaultAsync();

                var roundCount = roundCountResult?.Count ?? 0;

                var sumPipeline = new EmptyPipelineDefinition<RoundSeatLog>()
                                    .Match(matchFilter)
                                    .Group(r => 1, g => new
                                    {
                                        Contribution = g.Sum(x => x.Contribution),
                                        RakeGold = g.Sum(x => x.RakeGold),
                                        GoldAdd = g.Sum(x => x.GoldAdd)
                                    });

                var sumResult = await collectionR.Aggregate(sumPipeline, options).FirstOrDefaultAsync();

                return new SummaryData
                {
                    PlayerCount = (int)playerCount,
                    RoundCount = (int)roundCount,
                    Contribution = sumResult?.Contribution ?? 0,
                    RakeGold = sumResult?.RakeGold ?? 0,
                    GoldAdd = sumResult?.GoldAdd ?? 0
                };
            }
        }

        public FilterDefinition<PlayerGameLog> GetFilterDefinitionPlayerGameLog(Filter filter)
        {
            var filterBuilder = Builders<PlayerGameLog>.Filter;
            var filters = filterBuilder.Gte(x => x.StartDateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.EndDateTime, filter.EndDateTime);

            if (!string.IsNullOrEmpty(filter.AgentName))
            {
                var agents = _agentService.GetAgents();
                var agent = agents.FirstOrDefault(x => x.AgentName == filter.AgentName);

                if (agent == null)
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, -1);
                }
                else
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, agent.Id);
                }
            }

            if (filter.ClientUid != null)
            {
                filters &= filterBuilder.Eq(x => x.ClientUid, filter.ClientUid);
            }

            if (!string.IsNullOrEmpty(filter.Account))
            {
                filters &= filterBuilder.Eq(x => x.Account, filter.Account);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                filters &= filterBuilder.Eq(x => x.Nickname, filter.Search);
            }

            if (_user.IsAuthenticated)
            {
                if (_user.Role == Role.Agent)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.AgentId);
                else if (_user.Role == Role.GA)
                    filters &= filterBuilder.Eq(x => x.GaId, _user.GaId);
            }
            else
            {
                if (filter.GaId != null)
                    filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);

                if (filter.AgentId != null)
                    filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            return filters;
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<RoundSeatLog> GetFilterDefinition(Filter filter)
        {
            var filterBuilder = Builders<RoundSeatLog>.Filter;

            var filters = filterBuilder.Gte(x => x.RoundEndTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.RoundEndTime, filter.EndDateTime);

            if (filter.Id != null)
            {
                filters &= filterBuilder.Eq(x => x.Id, filter.Id);
            }

            if (filter.BetId != null)
            {
                filters &= filterBuilder.Eq(x => x.BetId, filter.BetId);
            }

            if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);
            }

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            if (!string.IsNullOrEmpty(filter.AgentName))
            {
                var agents = _agentService.GetAgents();
                var agent = agents.FirstOrDefault(x => x.AgentName == filter.AgentName);

                if (agent == null)
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, -1);
                }
                else
                {
                    filters &= filterBuilder.Eq(x => x.AgentId, agent.Id);
                }
            }

            if (filter.ClientUid != null)
            {
                var orFilter = filterBuilder.Or(
                    filterBuilder.Eq(x => x.ClientUid, filter.ClientUid),
                    filterBuilder.Eq(x => x.Uid, filter.ClientUid)
                );

                filters &= orFilter;
            }

            if (!string.IsNullOrEmpty(filter.Account))
            {
                filters &= filterBuilder.Eq(x => x.Account, filter.Account);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                filters &= filterBuilder.Eq(x => x.Nickname, filter.Search);
            }

            #region PlayerGameLog 表沒有的查詢條件

            if (!string.IsNullOrEmpty(filter.RoundId))
            {
                filters &= filterBuilder.Eq(x => x.RoundId, filter.RoundId);
            }

            if (filter.SeaType != null)
            {
                filters &= filterBuilder.Eq(x => x.SeaType, (int)filter.SeaType);
            }

            if (filter.ServerId != null)
            {
                filters &= filterBuilder.Eq(x => x.ServerId, (int)filter.ServerId);
            }

            if (filter.ExcelIdList != null && filter.ExcelIdList.Any())
            {
                filters &= filterBuilder.In(x => x.Id, filter.ExcelIdList);
            }

            #endregion PlayerGameLog 表沒有的查詢條件

            if (_user.IsAuthenticated)
            {
                if (_user.Role == Role.Agent)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.AgentId);
                else if (_user.Role == Role.GA)
                    filters &= filterBuilder.Eq(x => x.GaId, _user.GaId);
            }

            return filters;
        }

        public FilterDefinition<RoundHourlySummary> GetFilterDefinition(HourlyFilter filter)
        {
            var filterBuilder = Builders<RoundHourlySummary>.Filter;
            var filters = filterBuilder.Empty;

            if (filter.StartDateTime.HasValue)
            {
                filters &= filterBuilder.Gte(x => x.StartTime, filter.StartDateTime);
            }

            if (filter.EndDateTime.HasValue)
            {
                filters &= filterBuilder.Lte(x => x.EndTime, filter.EndDateTime);
            }

            if (filter.Uid.HasValue)
            {
                filters &= filterBuilder.Eq(x => x.Uid, filter.Uid);
            }

            return filters;

        }

        #endregion List

        #region Summary

        /// <summary>
        /// 是否可以從MongoDB彙總取得Summary
        /// </summary>
        /// <returns></returns>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (filter.ClientUid != null)
                return false;

            if (!string.IsNullOrEmpty(filter.Account))
                return false;

            if (!string.IsNullOrEmpty(filter.RoundId))
                return false;

            if (filter.SeaType != null)
                return false;

            if (filter.ServerId != null)
                return false;

            if (!string.IsNullOrEmpty(filter.Search))
                return false;

            return true;
        }

        public bool CanRetrieveSummaryFromPlayerGameLog(Filter filter)
        {
            if (!string.IsNullOrEmpty(filter.RoundId))
                return false;

            if (filter.SeaType != null)
                return false;

            if (filter.ServerId != null)
                return false;

            if (filter.ExcelIdList != null && filter.ExcelIdList.Any())
                return false;

            if (filter.SeaType != null)
                return false;

            return true;
        }

        #endregion Summary

        #region PlayerGameLogByDay & RoundCount

        /// <summary>
        /// 從起始日更新玩家牌局記錄統計到本日
        /// </summary>
        /// <param name="startDateTime"></param>
        public async Task UpdatePlayerGameLogFromDateAsync(DateTime startDateTime)
        {
            var today = DateTime.Today;
            var diffDays = Math.Abs((today - startDateTime).Days);

            for (var i = 0; i <= diffDays; i++)
            {
                var migrateDate = startDateTime.AddDays(i);
                await UpdatePlayerGameLogByDay(migrateDate);
            }
        }

        public async Task UpdatePlayerGameLogHourlySummaryAsync()
        {
            var now = DateTime.Now;
            var endDateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);

            var startDateTime = await GetEarliestSummaryTimeAsync(endDateTime);

            while (startDateTime <= endDateTime)
            {
                await UpdatePlayerGameLogSummaryByHour(startDateTime);
                startDateTime = startDateTime.AddHours(1);
            }
        }
                
        /// <summary>
        /// 從起始日更新單日玩家牌局記錄統計到本日
        /// </summary>
        /// <param name="startDateTime"></param>
        public async Task UpdateRoundCountFromDateAsync(DateTime startDateTime)
        {
            var today = DateTime.Today;
            var diffDays = Math.Abs((today - startDateTime).Days);

            for (var i = 0; i <= diffDays; i++)
            {
                var migrateDate = startDateTime.AddDays(i);
                await UpdateRoundCountByDay(migrateDate);
            }
        }

        /// <summary>
        /// 更新玩家牌局記錄統計(每小時) - RoundHourlySummary
        /// </summary>
        /// <returns></returns>
        public async Task UpdateRoundHourlySummaryAsync()
        {
            var now = DateTime.Now;

            // 到上 1 小時的整點開始
            var startDateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddHours(-1);

            // 到上 1 小時的最後 1 秒結束
            var endDateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddSeconds(-1);

            while (startDateTime < endDateTime)
            {
                await UpdateRoundSeatLogHourlySummaryAsync(startDateTime);
                startDateTime = startDateTime.AddHours(1);
            }
        }

        /// <summary>
        /// 更新玩家牌局記錄統計(24小時內) - RoundDailySummary
        /// </summary>
        /// <returns></returns>
        public async Task UpdateRoundDailySummaryAsync()
        {
            var now = DateTime.Now;

            // 從 24 小時前的整點開始
            var startDateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddHours(-24);

            // 到上 1 小時的最後 1 秒結束
            var endDateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddSeconds(-1);

            await AddOrUpdateRoundSeatLogSummaryLast24HoursAsync(startDateTime, endDateTime);
        }

        /// <summary>
        /// 取得最早需要彙總的時間
        /// </summary>
        /// <param name="defaultTime"></param>
        /// <returns></returns>
        private async Task<DateTime> GetEarliestSummaryTimeAsync(DateTime defaultTime)
        {
            var summaryCollection = _mongoDb.GetCollection<PlayerGameLogHourlySummary>();
            var firstSummary = await summaryCollection
                .Find(_ => true)
                .SortByDescending(x => x.SummaryTime)
                .Limit(1)
                .FirstOrDefaultAsync();

            DateTime? earliest = null;

            if (firstSummary != null)
            {
                earliest = firstSummary.SummaryTime.AddHours(1);
            }
            else
            {
                var seatCollection = _mongoDb.GetCollection<RoundSeatLog>();
                var firstSeatLog = await seatCollection
                    .Find(_ => true)
                    .SortBy(x => x.RoundEndTime)
                    .Limit(1)
                    .FirstOrDefaultAsync();

                if (firstSeatLog != null)
                {
                    earliest = new DateTime(
                        firstSeatLog.RoundEndTime.Year,
                        firstSeatLog.RoundEndTime.Month,
                        firstSeatLog.RoundEndTime.Day,
                        firstSeatLog.RoundEndTime.Hour,
                        0, 0
                    );
                }
            }

            return (earliest.HasValue && earliest.Value < defaultTime) ? earliest.Value : defaultTime;
        }

        /// <summary>
        /// 新增玩家牌局記錄統計
        /// </summary>
        /// <param name="startDateTime"></param>
        /// <param name="endDateTime"></param>
        /// <returns></returns>
        private async Task AddOrUpdatePlayerGameLogByDayAsync(DateTime startDateTime, DateTime endDateTime)
        {
            var now = DateTime.Now;

            var filter = new Filter
            {
                StartDateTime = startDateTime,
                EndDateTime = endDateTime
            };

            var collection = _mongoDb.GetCollection<RoundSeatLog>();
            var matchFilter = GetFilterDefinition(filter);

            var pipeline = new EmptyPipelineDefinition<RoundSeatLog>()
              .Match(matchFilter)
              .Group(r => new { r.GaId, r.AgentId, r.ClientUid, r.Uid, r.Account },
                  x => new PlayerGameLog
                  {
                      GaId = x.Key.GaId,
                      AgentId = x.Key.AgentId,
                      ClientUid = x.Key.ClientUid,
                      Uid = x.Key.Uid,
                      Account = x.Key.Account,
                      Nickname = x.FirstOrDefault().Nickname,
                      StartDateTime = startDateTime,
                      EndDateTime = endDateTime,
                      Contribution = x.Sum(y => y.Contribution),
                      RoundIdCount = x.Select(y => y.RoundId).Distinct().Count(),
                      GoldAdd = x.Sum(y => y.GoldAdd),
                      GoldNew = x.OrderBy(y => y.RoundEndTime).Last().GoldNew,
                      AF = x.Sum(y => y.AF == 2 ? 1 : 0),
                      ServerId1Count = x.Sum(y => y.ServerId == 1 ? 1 : 0),
                      ServerId2Count = x.Sum(y => y.ServerId == 2 ? 1 : 0),
                      ServerId3Count = x.Sum(y => y.ServerId == 3 ? 1 : 0),
                      ServerId4Count = x.Sum(y => y.ServerId == 4 || y.ServerId == 5 ? 1 : 0),
                      RakeGold = x.Sum(y => y.RakeGold),
                      AgentSplitAllGold = x.Sum(y => y.AgentSplitAllGold),
                      AgentSplitGold = x.Sum(y => y.AgentSplitGold),
                      BuyEvGoldCount = x.Sum(y => y.BuyEvGold > 0 ? 1 : 0),
                      BuyEvGold = x.Sum(y => y.BuyEvGold > 0 ? y.BuyEvGold : 0),
                      UpdateDateTime = now
                  }
              );

            var data = await collection.Aggregate(pipeline).ToListAsync();

            if (data.Count == 0)
            {
                return;
            }

            // 如果已經有當天的資料就先刪除再新增
            var playerCollection = _mongoDb.GetCollection<PlayerGameLog>();
            var oldData = await playerCollection.AsQueryable()
                .Where(x => x.StartDateTime == startDateTime && x.EndDateTime == endDateTime).ToListAsync();

            if (oldData.Count != 0)
            {
                var oldIds = oldData.Select(x => x.Id).ToList();
                await playerCollection.DeleteManyAsync(x => oldIds.Contains(x.Id));
            }

            var options = new InsertManyOptions { IsOrdered = false };

            await playerCollection.InsertManyAsync(data, options);
        }

        private async Task AddOrUpdatePlayerGameLogByHourAsync(DateTime startDateTime, DateTime endDateTime)
        {
            var now = DateTime.Now;

            var filter = new Filter
            {
                StartDateTime = startDateTime,
                EndDateTime = endDateTime
            };

            var collection = _mongoDb.GetCollection<RoundSeatLog>();
            var matchFilter = GetFilterDefinition(filter);

            var pipeline = new EmptyPipelineDefinition<RoundSeatLog>()
              .Match(matchFilter)
              .Group(r => new { r.ClientUid, r.Uid },
                  x => new PlayerGameLogHourlySummary
                  {
                      ClientUid = x.Key.ClientUid,
                      TotalGoldAdd = x.Sum(y => y.GoldAdd)
                  }
              );

            var aggResult = await collection.Aggregate(pipeline).ToListAsync();
            if (aggResult.Count == 0)
                return;

            var summaryCollection = _mongoDb.GetCollection<PlayerGameLogHourlySummary>();

            var bulkOps = aggResult.Select(x =>
            {
                var filter = Builders<PlayerGameLogHourlySummary>.Filter.And(
                    Builders<PlayerGameLogHourlySummary>.Filter.Eq(y => y.ClientUid, x.ClientUid),
                    Builders<PlayerGameLogHourlySummary>.Filter.Eq(y => y.SummaryTime, startDateTime)
                );

                var update = Builders<PlayerGameLogHourlySummary>.Update
                    .SetOnInsert(y => y.Id, ObjectId.GenerateNewId())
                    .Set(y => y.TotalGoldAdd, x.TotalGoldAdd)
                    .SetOnInsert(y => y.Year, startDateTime.Year)
                    .SetOnInsert(y => y.Month, startDateTime.Month)
                    .SetOnInsert(y => y.Day, startDateTime.Day)
                    .SetOnInsert(y => y.Hour, startDateTime.Hour)
                    .SetOnInsert(y => y.SummaryTime, startDateTime)
                    .Set(y => y.UpdateDateTime, now);

                return new UpdateOneModel<PlayerGameLogHourlySummary>(filter, update) { IsUpsert = true };
            }).ToList();

            await summaryCollection.BulkWriteAsync(bulkOps, new BulkWriteOptions { IsOrdered = false });
        }

        private async Task AddOrUpdateRoundSeatLogHourlySummaryAsync(DateTime startDateTime, DateTime endDateTime)
        {
            var now = DateTime.Now;

            var collection = _mongoDb.GetCollection<RoundSeatLog>();
            var matchFilter = GetFilterDefinition(new Filter
            {
                StartDateTime = startDateTime,
                EndDateTime = endDateTime
            });

            var logs = await collection.Find(matchFilter).ToListAsync();
            if (!logs.Any()) return;

            var summaryCollection = _mongoDb.GetCollection<RoundHourlySummary>();

            var summaries = logs
                .GroupBy(r => new { r.GaId, r.AgentId, r.Uid, r.Account })
                .Select(g =>
                {
                    var count = g.Count();
                    var totalProfit = g.Where(x => x.GoldAdd > 0).Sum(x => x.GoldAdd);
                    var totalLoss = g.Where(x => x.GoldAdd < 0).Sum(x => x.GoldAdd);
                    var netProfit = g.Sum(x => x.GoldAdd);
                    var totalAllinCount = g.Count(x => x.AF == (int)AF.Allin);
                    var preflopAllinCount = g.Count(x => HasFlag(x.PreflopAllin, PreflopAllinFlag.PreflopAllin));
                    var weakHandCount = g.Count(r =>
                        !(_cardClassifier.HandCardType(r.Card, r.ServerId) == CardType.StrongHands)
                    );
                    var weakHandAllinCount = g.Count(r =>
                        r.AF == (int)AF.Allin &&
                        !(_cardClassifier.HandCardType(r.Card, r.ServerId) == CardType.StrongHands)
                    );
                    var totalAllinSecs = g.Sum(x => x.AllinSecs);
                    var averageBetSecs = count > 0 ? TimeSpan.FromMilliseconds(g.Sum(x => x.AverageBetSeconds)).TotalSeconds / count : 0;
                    var averageBetDeviationSecs = count > 0 ? TimeSpan.FromMilliseconds(g.Sum(x => x.AverageBetDeviationSeconds)).TotalSeconds / count : 0;

                    return new RoundHourlySummary
                    {
                        Id = GenerateSummaryId(startDateTime, endDateTime, g.Key.Uid),
                        GaId = g.Key.GaId,
                        AgentId = g.Key.AgentId,
                        Uid = g.Key.Uid,
                        Account = g.Key.Account,
                        RoundCount = count,
                        TotalProfit = totalProfit,
                        TotalLoss = totalLoss,
                        NetProfit = netProfit,
                        TotalAllinCount = totalAllinCount,
                        PreflopAllinCount = preflopAllinCount,
                        WeakHandCount = weakHandCount,
                        WeakHandAllinCount = weakHandAllinCount,
                        TotalAllinSecs = totalAllinSecs,
                        AverageBetSecs = averageBetSecs,
                        AverageBetDeviationSecs = averageBetDeviationSecs,
                        StartTime = startDateTime,
                        EndTime = endDateTime,
                        UpdateTime = now
                    };
                }).ToList();

            var deleteFilter = Builders<RoundHourlySummary>.Filter.Eq(x => x.StartTime, startDateTime);
            await summaryCollection.DeleteManyAsync(deleteFilter);
            await summaryCollection.InsertManyAsync(summaries);
        }
        
        private async Task AddOrUpdateRoundSeatLogSummaryLast24HoursAsync(DateTime startDateTime, DateTime endDateTime)
        {
            var now = DateTime.Now;

            var filter = new HourlyFilter
            {
                StartDateTime = startDateTime,
                EndDateTime = endDateTime
            };

            var collection = _mongoDb.GetCollection<RoundHourlySummary>();
            var matchFilter = GetFilterDefinition(filter);

            var pipeline = new EmptyPipelineDefinition<RoundHourlySummary>()
              .Match(matchFilter)
              .Group(r => new { r.GaId, r.AgentId, r.Uid, r.Account },
                  x => new RoundDailySummary
                  {
                      Id = x.Key.Uid.ToString(),
                      GaId = x.Key.GaId,
                      AgentId = x.Key.AgentId,
                      Uid = x.Key.Uid,
                      Account = x.Key.Account,
                      RoundCount = x.Sum(x => x.RoundCount),
                      TotalProfit = x.Sum(x => x.TotalProfit),
                      TotalLoss = x.Sum(x => x.TotalLoss),
                      NetProfit = x.Sum(x => x.NetProfit),
                      TotalAllinCount = x.Sum(x => x.TotalAllinCount),
                      PreflopAllinCount = x.Sum(x => x.PreflopAllinCount),
                      WeakHandCount = x.Sum(x => x.WeakHandCount),
                      WeakHandAllinCount = x.Sum(x => x.WeakHandAllinCount),
                      TotalAllinSecs = x.Sum(x => x.TotalAllinSecs),
                      AverageBetSecs = x.Sum(y => y.AverageBetSecs),
                      AverageBetDeviationSecs = x.Sum(y => y.AverageBetDeviationSecs)
                  }
              );

            var aggResult = await collection.Aggregate(pipeline).ToListAsync();
            if (!aggResult.Any()) return;

            aggResult.ForEach(x =>
            {
                var count = x.RoundCount;
                x.AverageBetSecs = count > 0 ? x.AverageBetSecs / count : 0;
                x.AverageBetDeviationSecs = count > 0 ? x.AverageBetDeviationSecs / count : 0;
            });

            var summaryCollection = _mongoDb.GetCollection<RoundDailySummary>();

            var bulkOps = aggResult.Select(x =>
            {
                var filter = Builders<RoundDailySummary>.Filter.Eq(y => y.Uid, x.Uid);

                var update = Builders<RoundDailySummary>.Update
                    .SetOnInsert(y => y.Id, x.Id)
                    .SetOnInsert(y => y.GaId, x.GaId)
                    .SetOnInsert(y => y.AgentId, x.AgentId)
                    .SetOnInsert(y => y.Uid, x.Uid)
                    .SetOnInsert(y => y.Account, x.Account)
                    .Set(y => y.RoundCount, x.RoundCount)
                    .Set(y => y.TotalProfit, x.TotalProfit)
                    .Set(y => y.TotalLoss, x.TotalLoss)
                    .Set(y => y.NetProfit, x.NetProfit)
                    .Set(y => y.TotalAllinCount, x.TotalAllinCount)
                    .Set(y => y.PreflopAllinCount, x.PreflopAllinCount)
                    .Set(y => y.WeakHandCount, x.WeakHandCount)
                    .Set(y => y.WeakHandAllinCount, x.WeakHandAllinCount)
                    .Set(y => y.TotalAllinSecs, x.TotalAllinSecs)
                    .Set(y => y.AverageBetSecs, x.AverageBetSecs)
                    .Set(y => y.AverageBetDeviationSecs, x.AverageBetDeviationSecs)
                    .Set(y => y.StartTime, startDateTime)
                    .Set(y => y.EndTime, endDateTime)
                    .Set(y => y.UpdateTime, now);                    

                return new UpdateOneModel<RoundDailySummary>(filter, update) { IsUpsert = true };
            }).ToList();

            await summaryCollection.BulkWriteAsync(bulkOps, new BulkWriteOptions { IsOrdered = false });
        }

        /// <summary>
        /// 更新單日玩家牌局記錄統計
        /// </summary>
        /// <param name="migrateDate"></param>
        private async Task UpdatePlayerGameLogByDay(DateTime migrateDate)
        {
            var startDateTime = migrateDate.Date;
            var endDateTime = startDateTime.Date.AddDays(1).AddSeconds(-1);
            await AddOrUpdatePlayerGameLogByDayAsync(startDateTime, endDateTime);
        }

        /// <summary>
        /// 更新玩家盈虧記錄 - 每小時統計
        /// </summary>
        /// <param name="migrateDate"></param>
        private async Task UpdatePlayerGameLogSummaryByHour(DateTime migrateDate)
        {
            var startDateTime = new DateTime(migrateDate.Year, migrateDate.Month, migrateDate.Day, migrateDate.Hour, 0, 0);
            var endDateTime = startDateTime.AddHours(1).AddSeconds(-1);
            await AddOrUpdatePlayerGameLogByHourAsync(startDateTime, endDateTime);
        }
                
        /// <summary>
        /// 更新玩家牌局記錄統計(每小時)
        /// </summary>
        /// <param name="migrateDate"></param>
        /// <returns></returns>
        private async Task UpdateRoundSeatLogHourlySummaryAsync(DateTime startDateTime)
        {
            var endDateTime = startDateTime.AddHours(1).AddSeconds(-1);
            await AddOrUpdateRoundSeatLogHourlySummaryAsync(startDateTime, endDateTime);
        }

        /// <summary>
        /// 更新總代理, 代理商區間內的牌局數統計
        /// </summary>
        /// <param name="startDateTime"></param>
        /// <param name="endDateTime"></param>
        private async Task UpdateRoundCount(DateTime startDateTime, DateTime endDateTime)
        {
            var now = DateTime.Now;
            var filter = new Filter
            {
                StartDateTime = startDateTime,
                EndDateTime = endDateTime
            };

            var collection = _mongoDb.GetCollection<RoundSeatLog>();
            var matchFilter = GetFilterDefinition(filter);

            var pipelineAgent = new EmptyPipelineDefinition<RoundSeatLog>()
            .Match(matchFilter)
            .Group(r => new { r.GaId, r.AgentId },
                x => new RoundCount
                {
                    GaId = x.Key.GaId,
                    AgentId = x.Key.AgentId,
                    Count = x.Select(y => y.RoundId).Distinct().Count(),
                    UpdateDateTime = now,
                    StartDateTime = startDateTime,
                    EndDateTime = endDateTime
                }
            );
            var data = collection.Aggregate(pipelineAgent).ToList();

            var pipelineGA = new EmptyPipelineDefinition<RoundSeatLog>()
            .Match(matchFilter)
            .Group(r => new { r.GaId },
                x => new RoundCount
                {
                    GaId = x.Key.GaId,
                    AgentId = null,
                    Count = x.Select(y => y.RoundId).Distinct().Count(),
                    UpdateDateTime = now,
                    StartDateTime = startDateTime,
                    EndDateTime = endDateTime
                }
            );
            var dataGA = collection.Aggregate(pipelineGA).ToList();
            data.AddRange(dataGA);

            var pipelineTotal = new EmptyPipelineDefinition<RoundSeatLog>()
                .Match(matchFilter)
                .Group(r => 1,
                    x => new RoundCount
                    {
                        GaId = null,
                        AgentId = null,
                        Count = x.Select(x => x.RoundId).Distinct().Count(),
                        UpdateDateTime = now,
                        StartDateTime = startDateTime,
                        EndDateTime = endDateTime
                    }
                );
            var dataTotal = collection.Aggregate(pipelineTotal).ToList();
            data.AddRange(dataTotal);

            var roundCountCollection = _mongoDb.GetCollection<RoundCount>();
            var oldData = roundCountCollection.AsQueryable()
                .Where(x => x.StartDateTime == startDateTime && x.EndDateTime == endDateTime)
                .ToList();

            if (oldData.Any())
            {
                var oldIds = oldData.Select(x => x.Id).ToList();
                roundCountCollection.DeleteMany(x => oldIds.Contains(x.Id));
            }

            var options = new InsertManyOptions { IsOrdered = false };
            if (!data.Any())
            {
                return;
            }

            roundCountCollection.InsertMany(data, options);
        }

        /// <summary>
        /// 更新單日總代理, 代理商區間內的牌局數統計
        /// </summary>
        /// <param name="migrateDate"></param>
        private async Task UpdateRoundCountByDay(DateTime migrateDate)
        {
            var startDateTime = migrateDate.Date;
            var endDateTime = startDateTime.Date.AddDays(1).AddSeconds(-1);
            await UpdateRoundCount(startDateTime, endDateTime);
        }

        #endregion PlayerGameLogByDay & RoundCount

        public async Task<IEnumerable<RoundSeatLog>> GetByRoundIdAsync(string roundId)
        {
            var collection = _mongoDb.GetCollection<RoundSeatLog>();

            var filterBuilder = Builders<RoundSeatLog>.Filter;
            var filter = filterBuilder.Eq(x => x.RoundId, roundId);

            var find = await collection.FindAsync(filter);

            return await find.ToListAsync();
        }

        private static string GenerateSummaryId(DateTime start, DateTime end, long uid)
        {
            return $"{start:yyyyMMddHHmm}_{end:yyyyMMddHHmm}_u{uid}";
        }

        private static bool HasFlag(int value, PreflopAllinFlag flag)
        {
            return ((PreflopAllinFlag)value & flag) == flag;
        }
    }
}