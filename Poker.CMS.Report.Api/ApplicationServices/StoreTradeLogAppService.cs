using AutoMapper;
using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog;
using Filter = Poker.CMS.Report.Domain.DTOs.StoreTradeLog.Filter;
using SummaryData = Poker.CMS.Report.Domain.DTOs.StoreTradeLog.SummaryData;
using DbModel = Poker.CMS.Report.Infrastructure.Entities.MongoDB;

using Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog;

using Poker.CMS.Report.Api.Models.Api.Request.StoreTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog;
using Poker.CMS.Report.Domain.Services.Report;
using Microsoft.AspNetCore.Mvc.Filters;
using MySqlX.XDevAPI.Common;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    /// <summary>
    /// Store Trade Log App Service
    /// </summary>
    /// <seealso cref="IStoreTradeLogAppService" />
    public class StoreTradeLogAppService(
        IMapper mapper,
        IStringLocalizer localizer,
        IFilterFactory<Filter, StoreTradeLog> filterFactory,
        IMigrateProcessorEndTime<DbModel.StoreTradeLog> migrateProcessor,
        IReportService<DbModel.StoreTradeLog, DbModel.StoreTradeLogSummary, Filter, SummaryData> reportService
        ) : IStoreTradeLogAppService
    {
        #region Migrate to MongoDb

        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        public async Task<long> Migrate(DateTime endTime)
        {
            var result = await migrateProcessor.MigrateListAsync(endTime);

            if (result.RecordCount > 0)
                reportService.MigrateRealtimeSummaryAsync();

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
        /// Gets the list.V2
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public async Task<StoreTradeLogResponse> GetList(QueryStoreTradeLog query)
        {
            var filter = await filterFactory.CreateAsync(query);
            var response = await GenerateListAsync(filter);
            var converted = mapper.Map<StoreTradeLogResponse>(response);
            return converted;
        }

        private async Task<StoreTradeLogResponse> GenerateListAsync(Filter filter)
        {
            (IEnumerable<DbModel.StoreTradeLog> list, long totalCount) = await reportService.GetListAsync(filter);

            // 取得當前區間的彙總
            var summary = await reportService.GetSummaryAsync(filter);

            return new StoreTradeLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiRecord(list),
                Msg = totalCount == 0 ? localizer["No Data"] : string.Empty,
                Summary = ConvertToApiSummary(summary)
            };
        }

        private List<ApiResponse.StoreTradeLog> ConvertToApiRecord(IEnumerable<DbModel.StoreTradeLog> pageResultList)
        {
            var list = pageResultList.Select(r => new ApiResponse.StoreTradeLog
            {
                OrderId = r.OrderId,
                AgentName = r.AgentName,
                Account = r.Account,
                Nickname = r.Nickname,
                ProductId = r.ProductId,
                ProductName = r.ProductName,
                Gold = Formatter.GetAmount(r.Gold),
                GaSplit = Formatter.GetPercentage(r.GaSplit),
                GaSplitGold = Formatter.GetAmount(r.GaSplitGold),
                AgentSplit = Formatter.GetPercentage(r.AgentSplit),
                AgentSplitGold = Formatter.GetAmount(r.AgentSplitGold),
                CreateTime = Formatter.GetLocalDateTime(r.CreateTime),
            }).ToList();

            return list;
        }

        private ApiResponse.StoreTradeLogSummary ConvertToApiSummary(DbModel.StoreTradeLogSummary summary)
        {
            return new ApiResponse.StoreTradeLogSummary
            {
                GoldAmount = Formatter.GetAmount(summary.GoldAmount),
                GaSplitGoldAmount = Formatter.GetAmount(summary.GaSplitGoldAmount),
                AgentSplitGoldAmount = Formatter.GetAmount(summary.AgentSplitGoldAmount)
            };
        }

        #endregion Get List

        #region Get List For Agent

        public async Task<StoreTradeLogResponseForAgent> GetListForAgent(QueryStoreTradeLogForAgent query)
        {
            var filter = await filterFactory.CreateAsync(query);
            return await GetListForAgent(filter);
        }

        public async Task<StoreTradeLogResponseForAgent> GetListForAgent(Filter filter)
        {
            var response = new StoreTradeLogResponseForAgent();

            (IEnumerable<DbModel.StoreTradeLog> list, long totalCount) = await reportService.GetListAsync(filter);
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

        private List<ApiResponse.StoreTradeLogForAgent> ConvertToApiRecordForAgent(IEnumerable<DbModel.StoreTradeLog> pageResultList)
        {
            var list = pageResultList.Select(r => new StoreTradeLogForAgent
            {
                Id = r.Pk,
                OrderId = r.OrderId,
                Account = r.Account,
                Nickname = r.Nickname,
                Product_id = int.TryParse(r.ProductId, out int productId) ? productId : 0,
                Product_name = r.ProductName,
                Gold = r.Gold,
                GaSplit = r.GaSplit,
                GaSplitGold = r.GaSplitGold,
                AgentSplit = r.AgentSplit,
                AgentSplitGold = r.AgentSplitGold,
                CreateTime = Formatter.ToUnixTimestamp(r.CreateTime)
            }).ToList();

            return list;
        }

        #endregion Get List For Agent
    }
}