using System.Diagnostics;
using Microsoft.Extensions.Options;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Shared.Settings;
using IExceptionHandler = Poker.CMS.Report.Api.Exceptions.Interface.IExceptionHandler;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// Migration App Service (注意此為 app service 的最上層，不能被其他 app service inject)
    /// </summary>
    public class MigrationAppService(
        IAgentProfitOldAppService agentProfitOldAppService,
        IRoundSeatLogAppService roundSeatLogAppService,
        IEVCashoutLogAppService eVCashoutLogAppService,
        ITableProfitLogAppService tableProfitLogAppService,
        IPlayerTransferAppService agentTransferAppService,
        IProfitLogAppService profitLogAppService,
        IDashboardAppService dashboardAppService,
        IHostProfitLogAppService hostProfitLogAppService,
        IStoreTradeLogAppService storeTradeLogAppService,
        IDepositLogAppService depositLogAppService,
        ILogger<MigrationAppService> logger,
        IExceptionHandler exceptionHandler,
        IRoundLogAppService roundLogAppService,
        IPlayerTotalProfitLogAppService playerTotalProfitLogAppService,
        IAgentProfitAppService agentProfitAppService,
        IEVEarningsAppService evEarningsAppService,
        IShopEarningsAppService shopEarningsAppService,
        IOptions<AppSettings> settings,
        IMigrateLogService migrateLogService) : IMigrationAppService
    {
        private readonly AppSettings _settings = settings.Value;

        /// <summary>
        /// Migrate MariaDB report data to MongoDB
        /// </summary>
        public async Task Migrate()
        {
            var startTime = DateTime.Now;
            var endTime = startTime.MigrationEndTime(_settings.Migration.RunEveryMinutes);

            // 有 EndTime 的 Migrate 都是 Migrate 到 EndTime 之前的資料
            await RunAsync(agentProfitOldAppService.Migrate, endTime);
            await RunAsync(agentTransferAppService.Migrate, endTime);
            await RunAsync(depositLogAppService.Migrate, endTime);
            await RunAsync(roundLogAppService.Migrate, endTime);
            await RunAsync(roundSeatLogAppService.Migrate, endTime);
            await RunAsync(eVCashoutLogAppService.Migrate, endTime);
            await RunAsync(hostProfitLogAppService.Migrate, endTime);
            await RunAsync(storeTradeLogAppService.Migrate, endTime);
            await RunAsync(tableProfitLogAppService.Migrate, endTime);
            await RunAsync(profitLogAppService.Migrate, endTime);
            await RunAsync(agentProfitAppService.Migrate, endTime); 
            await RunAsync(evEarningsAppService.Migrate, endTime);
            await RunAsync(shopEarningsAppService.Migrate, endTime);
            await RunAsync(dashboardAppService.Migrate);
            await RunAsync(playerTotalProfitLogAppService.Migrate);

            var completeTime = DateTime.Now;
            await migrateLogService.WriteAsync(startTime, completeTime);
        }

        /// <summary>
        /// 更新上個月的彙總資料
        /// </summary>
        public async Task UpdateSummaryLastMonthAsync()
        {
            await RunAsync(agentProfitOldAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(agentTransferAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(depositLogAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(roundSeatLogAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(eVCashoutLogAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(hostProfitLogAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(storeTradeLogAppService.UpdateSummaryLastMonthAsync);
            await RunAsync(tableProfitLogAppService.UpdateSummaryLastMonthAsync);
        }

        /// <summary>
        /// 更新上週的彙總資料
        /// </summary>
        public async Task UpdateSummaryLastWeekAsync()
        {
            await RunAsync(agentProfitOldAppService.UpdateSummaryLastWeekAsync);
            await RunAsync(agentTransferAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(depositLogAppService.UpdateSummaryLastWeekAsync);
            await RunAsync(roundSeatLogAppService.UpdateSummaryLastWeekAsync);
            await RunAsync(eVCashoutLogAppService.UpdateSummaryLastWeekAsync);
            await RunAsync(hostProfitLogAppService.UpdateSummaryLastWeekAsync);
            await RunAsync(storeTradeLogAppService.UpdateSummaryLastWeekAsync);
            await RunAsync(tableProfitLogAppService.UpdateSummaryLastWeekAsync);
        }

        /// <summary>
        /// 更新昨天的彙總資料
        /// </summary>
        public async Task UpdateSummaryYesterdayAsync()
        {
            await RunAsync(agentProfitOldAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(agentTransferAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(depositLogAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(roundSeatLogAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(eVCashoutLogAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(hostProfitLogAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(storeTradeLogAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(tableProfitLogAppService.UpdateSummaryYesterdayAsync);
            await RunAsync(dashboardAppService.UpdateSummaryYesterdayAsync);
        }

        private async Task RunAsync(Func<Task> action)
        {
            try
            {
                var methodName = action.Method.DeclaringType.FullName + "." + action.Method.Name;
                Stopwatch stopwatch = Stopwatch.StartNew();
                var startTime = DateTime.Now;

                await action();

                stopwatch.Stop();
                var endTime = DateTime.Now;

                logger.LogWarning($"Execution Time for {methodName}: {stopwatch.Elapsed.TotalSeconds:N2} s; start {startTime}; end {endTime}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "MigrationAppService failed");
                await exceptionHandler.HandleExceptionAsync(ex);
            }
        }

        private async Task RunAsync(Func<DateTime, Task> action, DateTime endTime)
        {
            try
            {
                var methodName = action.Method.DeclaringType.FullName + "." + action.Method.Name;
                Stopwatch stopwatch = Stopwatch.StartNew();
                var startTime = DateTime.Now;

                await action(endTime);

                stopwatch.Stop();
                var exeEndTime = DateTime.Now;

                logger.LogWarning($"Execution Time for {methodName}: {stopwatch.Elapsed.TotalSeconds:N2} s; start {startTime}; end {exeEndTime}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "MigrationAppService failed");
                await exceptionHandler.HandleExceptionAsync(ex);
            }
        }
    }
}