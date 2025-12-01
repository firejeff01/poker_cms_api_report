using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class PlayerTotalProfitLogAppService : IPlayerTotalProfitLogAppService
    {
        private readonly IMigratePlayerTotalProfitLogService _migrateService;

        public PlayerTotalProfitLogAppService(IMigratePlayerTotalProfitLogService migrateService)
        {
            _migrateService = migrateService;
        }

        #region Migrate
        public async Task Migrate()
        {
            await _migrateService.MigrateAsync();
        }
        #endregion
    }
}
