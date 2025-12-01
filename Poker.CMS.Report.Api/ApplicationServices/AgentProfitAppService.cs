using Autofac;
using AutoMapper;
using Microsoft.Extensions.Localization;
using MySqlX.XDevAPI.Common;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class AgentProfitAppService : IAgentProfitAppService
    {
        private readonly IStringLocalizer<AgentProfitAppService> _localizer;
        private readonly IMapper _mapper;
        private readonly IMigrateProcessorEndTime<MongoDBEntity.AgentProfit> _migrateProcessor;
        private readonly IMigrateAgentProfitService _migrateAgentProfitService;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        public AgentProfitAppService(
            IStringLocalizer<AgentProfitAppService> localizer,
            ILifetimeScope scope,
            IMapper mapper,
            IMigrateProcessorEndTime<MongoDBEntity.AgentProfit> migrateProcessor,
            IMigrateAgentProfitService migrateAgentProfitService,
            IRequestContext requestContext)
        {
            _localizer = localizer;
            _mapper = mapper;
            _migrateProcessor = migrateProcessor;
            _migrateAgentProfitService = migrateAgentProfitService;
            _requestContext = requestContext;
        }

        #region Migrate
        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        public async Task Migrate(DateTime endTime)
        {
            // Migrate agent earnings
            var result = await _migrateProcessor.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
            {
                await _migrateAgentProfitService.MigrateRoundErrorList(result.StartId, endTime);
            }
        }
        #endregion
    }
}
