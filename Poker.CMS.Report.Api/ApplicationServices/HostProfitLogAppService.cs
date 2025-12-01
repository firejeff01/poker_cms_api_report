using Microsoft.Extensions.Localization;
using MySqlX.XDevAPI.Common;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;

using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog;

using Filter = Poker.CMS.Report.Domain.DTOs.HostProfitLog.Filter;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryData = Poker.CMS.Report.Domain.DTOs.HostProfitLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// 私人房主分成紀錄
    /// </summary>
    public class HostProfitLogAppService(
        IStringLocalizer localizer,
        IMigrateProcessorEndTime<MongoDBEntity.HostProfitLog> migrateProcessor,
        IReportService<MongoDBEntity.HostProfitLog, MongoDBEntity.HostProfitLogSummary, Filter, SummaryData> reportService,
        IFilterFactory<Filter, ApiResponse.HostProfitLog> filterFactory
        ) : IHostProfitLogAppService
    {
        #region Migrate to MongoDb

        public async Task<long> Migrate(DateTime endTime)
        {
            var result = await migrateProcessor.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
            {
                await reportService.MigrateRealtimeSummaryAsync();
            }

            return result.RecordCount;
        }

        /// <summary>
        /// 更新上個月的彙總
        /// </summary>
        public async Task UpdateSummaryLastMonthAsync()
        {
            await reportService.UpsertAsync(QueryDateMode.LastMonth);
        }

        /// <summary>
        /// 更新上週的彙總
        /// </summary>
        public async Task UpdateSummaryLastWeekAsync()
        {
            await reportService.UpsertAsync(QueryDateMode.LastWeek);
        }

        /// <summary>
        /// 更新昨日彙總
        /// </summary>
        public async Task UpdateSummaryYesterdayAsync()
        {
            await reportService.UpsertAsync(QueryDateMode.Yesterday);
        }

        #endregion Migrate to MongoDb

        #region Get List

        /// <summary>
        /// 依據查詢條件取得清單及彙總資料 (V2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<HostProfitLogResponse> GetList(QueryHostProfitLog query)
        {
            var filter = await filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);

            return response;
        }

        private async Task<HostProfitLogResponse> GenerateListAsync(Filter filter)
        {
            (IEnumerable<MongoDBEntity.HostProfitLog> list, long totalCount) = await reportService.GetListAsync(filter);

            var summary = await reportService.GetSummaryAsync(filter);

            return new HostProfitLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiRecord(list),
                Summary = ConvertToApiSummary(summary),
                Msg = totalCount == 0 ? localizer["No Data"] : string.Empty
            };
        }

        private List<ApiResponse.HostProfitLog> ConvertToApiRecord(IEnumerable<MongoDBEntity.HostProfitLog> pageResultList)
        {
            var list = pageResultList.Select(r => new ApiResponse.HostProfitLog
            {
                TableId = r.TableId?.ToString() ?? "--",
                AgentName = r.AgentName,
                GameNickname = r.GameNickname,
                Account = r.Account,
                Nickname = r.Nickname,
                RoundId = r.RoundId?.ToString() ?? "--",
                Rake = Formatter.GetPercentage(r.Rake ?? 0),
                Amounts = Formatter.GetAmount(r.RakeAmounts),
                GoldOld = Formatter.GetAmount(r.GoldOld),
                GoldNew = Formatter.GetAmount(r.GoldNew),
                Cause = ((GoldCause)r.Cause).GetLocalizedDescription(),
                CreateTime = Formatter.GetLocalDateTime(r.CreateTime)
            }).ToList();

            return list;
        }

        private ApiResponse.HostProfitLogSummary ConvertToApiSummary(MongoDBEntity.HostProfitLogSummary summary)
        {
            return new ApiResponse.HostProfitLogSummary
            {
                Commission = Formatter.GetAmount(summary.Commission),
                Withdrawal = Formatter.GetAmount(summary.Withdrawal),
            };
        }

        #endregion Get List

        #region Get List For Agent

        public async Task<HostProfitLogResponseForAgent> GetListForAgent(QueryHostProfitLogForAgent query)
        {
            var filter = await filterFactory.CreateAsync(query);
            return await GetListForAgent(filter);
        }

        public async Task<HostProfitLogResponseForAgent> GetListForAgent(Filter filter)
        {
            var response = new HostProfitLogResponseForAgent();

            (IEnumerable<MongoDBEntity.HostProfitLog> list, long totalCount) = await reportService.GetListAsync(filter);
            response.RecordsTotal = (int)totalCount;
            if (totalCount == 0)
            {
                response.Msg = localizer["No Data"];
            }
            else
            {
                response.RecordsTotal = (int)totalCount;
                response.Data = ConvertToApiRecordForAgent(list);
            }

            return response;
        }

        private List<ApiResponse.HostProfitLogForAgent> ConvertToApiRecordForAgent(IEnumerable<MongoDBEntity.HostProfitLog> pageResultList)
        {
            var list = pageResultList.Select(r => new ApiResponse.HostProfitLogForAgent
            {
                ServerId = r.ServerId,
                Account = r.Account,
                Nickname = r.Nickname,
                RoundId = r.RoundId,
                TableId = long.TryParse(r.TableId, out long tableId) ? tableId : 0,
                Rake = r.Rake,
                Amounts = r.RakeAmounts,
                Cause = r.Cause,
                CreateTime = Formatter.ToUnixTimestamp(r.CreateTime)
            }).ToList();

            return list;
        }

        public async Task<HostProfitLogSummaryForAgent> GetSummaryListForAgent(QueryHostProfitLogForAgent query)
        {
            var filter = await filterFactory.CreateAsync(query);
            var summary = await reportService.GetSummaryAsync(filter);

            return new HostProfitLogSummaryForAgent
            {
                RakeGold = summary.RakeGold,
                Amounts = summary.Commission,
                WithdrawalGold = summary.Withdrawal
            };
        }

        #endregion Get List For Agent
    }
}