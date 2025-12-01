using Hangfire;
using Poker.CMS.Report.Api.ApplicationServices.Interface;

namespace Poker.CMS.Report.Api.Startup
{
    /// <summary>
    /// Service for startup tasks
    /// </summary>
    public class StartupService : IHostedService
    {
        private readonly IConfiguration _config;
        private readonly IHostApplicationLifetime _lifetime;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="lifetime"></param>
        /// <param name="config"></param>
        public StartupService(
            IHostApplicationLifetime lifetime,
            IConfiguration config
       )
        {
            _lifetime = lifetime;

            _config = config;
        }

        /// <summary>
        /// Start the service
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task StartAsync(CancellationToken cancellationToken)
        {
            var startHangfireServer = _config.GetValue<bool>("Hangfire:StartServer");

            _lifetime.ApplicationStarted.Register(() =>
            {
                // Add Job To Hangfire Server
                if (startHangfireServer)
                    AddJobs();
            });

            return Task.CompletedTask;
        }

        /// <summary>
        /// Stop the service
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            // Clean up if needed
            return Task.CompletedTask;
        }

        private void AddJobs()
        {
            var timeZoneValue = _config.GetValue<string>("Hangfire:Timezone");
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneValue);

            #region 有從 MariaDB 搬資料，要注意效能

            var options = new RecurringJobOptions
            {
                TimeZone = timeZone
            };

            // 每 runEveryMinutes 分鐘一次從 00:00 開始
            var runEveryMinutes = _config.GetValue<int>("Migration:RunEveryMinutes");
            RecurringJob.AddOrUpdate<IMigrationAppService>(
                $"{typeof(IMigrationAppService).Name}-Migrate",
                queue: "migrate",
                service => service.Migrate(),
                $"0-59/{runEveryMinutes} * * * *",
                options);

            #endregion 有從 MariaDB 搬資料，要注意效能

            #region 從 MongoDB 更新彙總資料

            //// 每天凌晨 00:00:20 重新計算一次昨天的彙總資料
            RecurringJob.AddOrUpdate<IMigrationAppService>(
                $"{typeof(IMigrationAppService).Name}-UpdateSummaryYesterday",
                queue: "migrate",
                service => service.UpdateSummaryYesterdayAsync(),
                "20 0 * * *",
                options);

            //// 每個週日凌晨 00:00:20 再重新計算一次上週的彙總資料
            RecurringJob.AddOrUpdate<IMigrationAppService>(
                $"{typeof(IMigrationAppService).Name}-UpdateSummaryLastWeek",
                queue: "migrate",
                service => service.UpdateSummaryLastWeekAsync(),
                "20 0 * * 0",
                options);

            //// 每個月1號凌晨 00:00:20 再重新計算一次上個月的彙總資料
            RecurringJob.AddOrUpdate<IMigrationAppService>(
                $"{typeof(IMigrationAppService).Name}-UpdateSummaryLastMonth",
                queue: "migrate",
                service => service.UpdateSummaryLastMonthAsync(),
                "20 0 1 * *",
                options);

            #endregion 從 MongoDB 更新彙總資料
        }
    }
}