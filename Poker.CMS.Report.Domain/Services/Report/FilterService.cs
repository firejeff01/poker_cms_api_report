using Microsoft.Extensions.Options;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Domain.Services.Report
{
    public class FilterService : IFilterService
    {
        private readonly IMigrateLogService _migrateLogService;
        private readonly AppSettings _settings;

        public FilterService(
            IMigrateLogService migrateLogService,
            IOptions<AppSettings> options)
        {
            _migrateLogService = migrateLogService ?? throw new ArgumentNullException(nameof(migrateLogService));
            _settings = options.Value;
        }

        private async Task<DateTime> GetLimitedEndTimeAsync(DateTime endTime)
        {
            var migrateEndTime = await _migrateLogService.GetCachedGetLastMigrateCompleteTime();
            migrateEndTime = migrateEndTime.MigrationEndTime(_settings.Migration.RunEveryMinutes);
            var limitedEndTime = endTime > migrateEndTime ? migrateEndTime : endTime;

            return limitedEndTime;
        }

        public DateTime GetEndTime(IReportFilter filter)
        {
            DateTime endTime;
            if (filter.DateMode != null)
            {
                endTime = filter.DateMode.Value.GetEndTime();
            }
            else if (filter.EndDateTime != default)
            {
                endTime = filter.EndDateTime;
            }
            else
            {
                endTime = DateTime.Today.AddDays(1).AddSeconds(-1);
            }

            return endTime;
        }

        public async Task<DateTime> GetEndTimeWithLimit(IReportFilter filter)
        {
            var endTime = GetEndTime(filter);

            var limited = await GetLimitedEndTimeAsync(endTime);

            return limited;
        }

        public DateTime GetStartDate(IReportFilter filter)
        {
            DateTime time;
            if (filter.DateMode != null)
            {
                time = filter.DateMode.Value.GetStartTime();
            }
            else if (filter.StartDateTime != default)
            {
                time = filter.StartDateTime;
            }
            else
            {
                time = DateTime.Today;
            }

            return time;
        }
    }
}