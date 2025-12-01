using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.Models;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Domain.Services.ReportFactory.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerTransfer.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.PlayerTransfer.SummaryData;

namespace Poker.CMS.Report.Domain.Services.ReportFactory
{
    /// <summary>
    /// 代理存提/玩家上下分記錄 Service
    /// </summary>
    /// <param name="mongoRepo"></param>
    /// <param name="user"></param>
    /// <param name="listService"></param>
    public class PlayerTransferService : IReportFactory<AgentTransfer, Filter, SummaryData>
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly User _user;

        public PlayerTransferService(
            IMongoDbRepository mongoRepo,
            ICurrentUserService currentUserService)
        {
            _mongoRepo = mongoRepo;
            _user = currentUserService.User;
        }

        /// <summary>
        /// 依據查詢條件取得 mongodb 的查詢條件
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public FilterDefinition<AgentTransfer> GetFilterDefinition(Filter filter)
        {
            var causes = new List<int> { (int)GoldCause.Deposit, (int)GoldCause.Withdrawal };

            var filterBuilder = Builders<AgentTransfer>.Filter;

            var filters = filterBuilder.Gte(x => x.CreateTime, filter.StartDateTime) &
                          filterBuilder.Lte(x => x.CreateTime, filter.EndDateTime);

            filters &= filterBuilder.In(x => x.Cause, causes);

            if (filter.GaId != null)
            {
                filters &= filterBuilder.Eq(x => x.GaId, filter.GaId);
            }

            if (filter.AgentId != null)
            {
                filters &= filterBuilder.Eq(x => x.AgentId, filter.AgentId);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                long clientUid;
                var isClentUid = long.TryParse(filter.Search, out clientUid);

                if (isClentUid)
                {
                    filters &= filterBuilder.Eq(x => x.ClientUid, clientUid);
                }
                else
                {
                    var agentNameFilter = filterBuilder.Eq(x => x.AgentName, filter.Search);
                    var companyNameFilter = filterBuilder.Eq(x => x.CompanyName, filter.Search);
                    var accountFilter = filterBuilder.Eq(x => x.Account, filter.Search);

                    var finalFilter = filterBuilder.Or(agentNameFilter, companyNameFilter, accountFilter);
                    filters &= finalFilter;
                }
            }

            if (filter.ExcelIdList != null && filter.ExcelIdList.Any())
            {
                filters &= filterBuilder.In(x => x.Id, filter.ExcelIdList);
            }

            if (_user.IsAuthenticated)
            {
                if (_user.Role == Role.Agent)
                    filters &= filterBuilder.Eq(x => x.AgentId, _user.AgentId);
                else if (_user.Role == Role.GA)
                    filters &= filterBuilder.Eq(x => x.GaId, _user.GaId);
            }

            return filters;
        }

        /// <summary>
        /// 根據查詢條件取得加總後的數據
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SummaryData> GetAggregatedSummaryAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<AgentTransfer>();
            var matchFilter = GetFilterDefinition(filter);
            matchFilter &= Builders<AgentTransfer>.Filter.Eq(x => x.ErrorCode, 1); // 只計算成功的交易

            var find = collection.Find(matchFilter);
            if (await find.AnyAsync())
            {
                var pipeline = new EmptyPipelineDefinition<AgentTransfer>()
                  .Match(matchFilter)
                  .Group(r => 1,
                      g => new SummaryData
                      {
                          Deposit = g.Sum(x => x.GoldAdd > 0 ? x.GoldAdd : 0),
                          Withdrawal = g.Sum(x => x.GoldAdd < 0 ? x.GoldAdd : 0),
                          DepositCount = g.Count(x => x.GoldAdd > 0),
                          WithdrawalCount = g.Count(x => x.GoldAdd < 0)
                      }
                  );

                return await collection.Aggregate(pipeline).FirstOrDefaultAsync();
            }

            return new SummaryData();
        }

        /// <summary>
        /// 只有基本的查詢條件(時間區間, DateMode, GA ID or Agent ID)
        /// </summary>
        /// <returns></returns>
        public bool CanRetrieveSummaryFromMongoDB(Filter filter)
        {
            if (filter.DateMode == null || filter.DateMode.Value == QueryDateMode.NotIndicated)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                return false;
            }

            return true;
        }
    }
}