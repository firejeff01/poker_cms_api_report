using AutoMapper;
using Microsoft.Extensions.Options;
using Poker.CMS.Report.Domain.Services.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Entities.TexasEarnings;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasShop.Interface;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigrateShopEarningsOldService : MigrateDataProviderDefault<ShopEarnings, StoreTradeLog>
    {
        private readonly IMigrateDataRepository<ShopEarnings> _repo;
        private readonly IAgentService _agentService;
        private readonly IAccountRepository _accountRepo;
        private readonly IProductListRepository _productListRepo;
        private readonly IMapper _mapper;
        private readonly IMongoDbRepository _mongoDb;

        public MigrateShopEarningsOldService(
            IMigrateDataRepository<ShopEarnings> repo,
            IMapper mapper,
            IOptions<AppSettings> settings,
            IAgentService agentService,
            IAccountRepository accountRepo,
            IProductListRepository productListRepo,
            IMongoDbRepository mongoDb
        ) : base(repo, mapper, settings, mongoDb)
        {
            _repo = repo;
            _agentService = agentService;
            _accountRepo = accountRepo;
            _productListRepo = productListRepo;
            _mapper = mapper;
            _mongoDb = mongoDb;
        }

        /// <summary>
        /// Get the list of data for migration
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="batchSize"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public override async Task<IEnumerable<StoreTradeLog>> GetBatchListAsync(long startId, int batchSize, DateTime endTime)
        {
            var data = await _repo.GetListAsync(startId, batchSize, endTime);
            var result = _mapper.Map<IEnumerable<StoreTradeLog>>(data);
            await SetMigrateExtraInfo(result);
            return result;
        }

        private async Task SetMigrateExtraInfo(IEnumerable<StoreTradeLog> data)
        {
            var agents = _agentService.GetAgents();
            var accounts = _accountRepo.GetList();
            var products = _productListRepo.GetList();

            foreach (var row in data)
            {
                var agent = agents.FirstOrDefault(x => x.Id == row.AgentId);
                var account = accounts.FirstOrDefault(x => x.Uid == row.Uid);
                var product = products.FirstOrDefault(x => x.Id == int.Parse(row.ProductId));
                row.AgentName = agent?.AgentName;
                row.Account = account?.ClientAccount;
                row.Nickname = account?.Nickname;
                row.ProductName = product?.NameP ?? string.Empty;
            }
        }
    }
}
