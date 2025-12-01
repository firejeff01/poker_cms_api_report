using Autofac;
using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class EVEarningsAppService : IEVEarningsAppService
    {
        private readonly IStringLocalizer<EVEarningsAppService> _localizer;
        private readonly IMapper _mapper;
        private readonly IMigrateProcessorEndTime<MongoDBEntity.EvEarning> _migrateProcessor;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        public EVEarningsAppService(
            IStringLocalizer<EVEarningsAppService> localizer,
            ILifetimeScope scope,
            IMapper mapper,
            IMigrateProcessorEndTime<MongoDBEntity.EvEarning> migrateProcessor,
            IRequestContext requestContext)
        {
            _localizer = localizer;
            _mapper = mapper;
            _migrateProcessor = migrateProcessor;
            _requestContext = requestContext;
        }

        #region Migrate
        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        public async Task Migrate(DateTime endTime)
        {
            // Migrate system_ev_earnings
            var result = await _migrateProcessor.MigrateListAsync(endTime);
        }
        #endregion
    }
}
