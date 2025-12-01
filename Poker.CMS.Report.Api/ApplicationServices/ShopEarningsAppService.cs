using Autofac;
using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class ShopEarningsAppService : IShopEarningsAppService
    {
        private readonly IStringLocalizer<ShopEarningsAppService> _localizer;
        private readonly IMapper _mapper;
        private readonly IMigrateProcessorEndTime<ShopEarning> _migrateProcessor;
        private readonly IRequestContext _requestContext;
        private readonly string SortField;
        public ShopEarningsAppService(
            IStringLocalizer<ShopEarningsAppService> localizer,
            ILifetimeScope scope,
            IMapper mapper,
            IMigrateProcessorEndTime<ShopEarning> migrateProcessor,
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
            // Migrate shop earnings
            var agentCount = await _migrateProcessor.MigrateListAsync(endTime);
        }
        #endregion
    }
}
