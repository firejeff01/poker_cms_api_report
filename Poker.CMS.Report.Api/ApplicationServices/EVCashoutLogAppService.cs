using AutoMapper;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MySqlX.XDevAPI.Common;
using Poker.CMS.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Common.Enums;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Common.Helpers;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Domain.Helpers;
using Poker.CMS.Report.Domain.Services;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using Poker.CMS.Report.Shared.Settings;
using ApiResponse = Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog;

using Filter = Poker.CMS.Report.Domain.DTOs.EVCashoutLog.Filter;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using SummaryData = Poker.CMS.Report.Domain.DTOs.EVCashoutLog.SummaryData;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class EVCashoutLogAppService(
        IReportService<MongoDBEntity.EVCashoutLog, MongoDBEntity.EVCashoutLogSummary, Filter, SummaryData> reportService,
        IMigrateProcessorEndTime<MongoDBEntity.EVCashoutLog> migrateProcessor,
        IExcelService<QueryEVCashoutLog, EVCashoutLog> excelService,
        IMapper mapper,
        IStringLocalizer localizer,
        IFilterFactory<Filter, ApiResponse.EVCashoutLog> filterFactory,
        IOptions<ExcelSettings> excelSettings,
        IRequestContext requestContext
        ) : IEVCashoutLogAppService
    {
        #region Migrate Data to MongoDB

        /// <summary>
        /// 搬資料到 MongoDB
        /// </summary>
        /// <returns></returns>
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

        #endregion Migrate Data to MongoDB

        #region Get Excel File

        /// <summary>
        /// 取得列表的 excel 資料
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFile(QueryEVCashoutLogExcel query)
        {
            var token = requestContext.CancellationToken;
            token.ThrowIfCancellationRequested();

            query.Sort = excelSettings.Value.SortField;
            var filter = await filterFactory.CreateAsync(query);

            int maxExportRows = excelSettings.Value.MaxExportRows;
            var count = await reportService.GetCountAsync(filter);
            if (count > maxExportRows)
                throw new BadRequestException(localizer["excel_export_row_limit_exceeded", maxExportRows]);

            int maxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            int sheetCount = (int)Math.Ceiling(count / (double)maxRowsPerSheet);
            for (int i = 0; i < sheetCount; i++)
            {
                token.ThrowIfCancellationRequested();

                var sheetData = await GetPagedData(filter, i, maxRowsPerSheet, token);

                if (sheetData != null && sheetData.Any())
                    excelService.AddSheet(query, sheetData, CreateSheetName(i));
            }

            return excelService.GetExcelStream();
        }

        private async Task<IEnumerable<ApiResponse.EVCashoutLog>> GetPagedData(Filter filter, int pageIndex, int pageSize, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            filter.SortDTO.Start = pageIndex * pageSize;
            filter.SortDTO.Length = pageSize;
            var (list, _) = await reportService.GetListAsync(filter);

            return ConvertToApiRecord(list, true);
        }

        private string CreateSheetName(int index) => $"Data{index + 1}";

        #endregion Get Excel File

        #region Get List

        /// <summary>
        /// 取得清單與彙總
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<EVCashoutLogResponse> GetList(QueryEVCashoutLog query)
        {
            var filter = await filterFactory.CreateAsync(query);
            filter = ConvertSortInFilter(filter);
            var response = await GenerateListAsync(filter);
            return response;
        }

        private async Task<EVCashoutLogResponse> GenerateListAsync(Filter filter)
        {
            // 取得清單和總筆數
            (IEnumerable<MongoDBEntity.EVCashoutLog> list, long totalCount) = await reportService.GetListAsync(filter);

            var summary = await reportService.GetSummaryAsync(filter);

            return new EVCashoutLogResponse
            {
                RecordsTotal = (int)totalCount,
                Data = ConvertToApiRecord(list),
                Summary = ConvertToApiSummary(summary),
                Msg = totalCount == 0 ? localizer["No Data"] : string.Empty
            };
        }

        private List<ApiResponse.EVCashoutLog> ConvertToApiRecord(IEnumerable<MongoDBEntity.EVCashoutLog> pageResultList, bool isForExcel = false)
        {
            var list = pageResultList.Select(r => new ApiResponse.EVCashoutLog
            {
                Id = r.Id.ToString(),
                AgentName = r.AgentName,
                Nickname = r.Nickname,
                Account = r.Account,
                ClientUid = r.ClientUid.ToString(),
                RoundId = r.RoundId,
                AllPots = r.AllPots,
                RoundType = r.RoundType,
                HandCard = isForExcel ? PokerService.ConvertCardToPokerValue(r.HandCard, " ") : r.HandCard,
                BoardCard = isForExcel ? PokerService.CombineCard(r.BoardCard, "", "") : r.BoardCard,
                PotsAllGold = Formatter.GetAmount(r.PotsAllGold),
                EvGold = Formatter.GetAmount(r.EvGold),
                EvEarnings = Formatter.GetAmount(r.EvEarnings),
                WinRate = Formatter.GetPercentage(r.WinRate),
                IsBuy = r.IsBuy,
                IsWin = r.IsWin,
                GetPots = r.GetPots,
                EvTime = Formatter.GetLocalDateTime(r.EvTime),
                IsBuyName = ConvertEVCashoutStatus(r.IsBuy),
                IsWinName = ConvertRoundResult(r.IsWin),
                GetPotsName = ConvertPotsStatus(r.GetPots),
                AllPotsName = $"{localizer["Side Pot"]}{r.AllPots}",
                RoundTypeName = EnumCacheHelper.RoundTypeDesc[(RoundType)r.RoundType]
            }).ToList();

            return list;
        }

        private EVCashoutLogSummary ConvertToApiSummary(MongoDBEntity.EVCashoutLogSummary summary)
        {
            return new EVCashoutLogSummary
            {
                EvTotalAmount = Formatter.GetAmount(summary.EvTotalAmount),
                EvTotalBonus = Formatter.GetAmount(summary.EvTotalBonus),
                EvTotalCount = summary.EvTotalCount.ToString("N0"),
                EvAcceptCount = summary.EvAcceptCount.ToString("N0"),
                EvRejectCount = summary.EvRejectCount.ToString("N0")
            };
        }

        #endregion Get List

        #region GetListForAgent

        public async Task<EVCashoutLogResponseForAgent> GetListForAgent(QueryEVCashoutLogForAgent query)
        {
            var filter = mapper.Map<Filter>(query);
            filter = ConvertSortInFilter(filter);
            return await GetListForAgent(filter);
        }

        private async Task<EVCashoutLogResponseForAgent> GetListForAgent(Filter filter)
        {
            var response = new EVCashoutLogResponseForAgent();

            // 取得清單和總筆數
            (IEnumerable<MongoDBEntity.EVCashoutLog> list, long totalCount) = await reportService.GetListAsync(filter);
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

        private List<ApiResponse.EVCashoutLogForAgent> ConvertToApiRecordForAgent(IEnumerable<MongoDBEntity.EVCashoutLog> pageResultList)
        {
            var list = pageResultList.Select(r =>
            {
                long evTimeUnix = Formatter.ToUnixTimestamp(r.EvTime);
                long roundStartTimeUnix = Formatter.ToUnixTimestamp(r.RoundStartTime);
                long roundEndTimeUnix = Formatter.ToUnixTimestamp(r.RoundEndTime);

                return new ApiResponse.EVCashoutLogForAgent
                {
                    Id = r.Pk,
                    TableId = r.TableId,
                    RoundId = r.RoundId,
                    Account = r.Account,
                    Nickname = r.Nickname,
                    SidePots = r.AllPots,
                    Pots = r.PotsAllGold,
                    HandCard = r.HandCard,
                    BoardCard = r.BoardCard,
                    EvCashout = r.EvGold,
                    EvEarnings = r.EvEarnings,
                    RoundType = r.RoundType,
                    WinRate = r.WinRate,
                    IsBuy = r.IsBuy,
                    IsWin = r.IsWin,
                    GetPots = r.GetPots,
                    EvTime = evTimeUnix,
                    RoundStartTime = roundStartTimeUnix,
                    RoundEndTime = roundEndTimeUnix
                };
            }).ToList();

            return list;
        }

        #endregion GetListForAgent

        #region Converter

        private Filter ConvertSortInFilter(Filter filter)
        {
            if (!string.IsNullOrEmpty(filter.SortDTO.Sort))
                filter.SortDTO.Sort = Poker.CMS.Common.Helpers.Converter.ConvertJsonPropertyToModelProperty<ApiResponse.EVCashoutLog>(filter.SortDTO.Sort);

            return filter;
        }

        private string ConvertEVCashoutStatus(int isBuy)
        {
            return isBuy switch
            {
                0 => localizer["Reject"],
                1 => localizer["Accept"],
                _ => null
            };
        }

        private string ConvertRoundResult(int isWin)
        {
            return isWin == 1 ? localizer["Win"] : "";
        }

        private string ConvertPotsStatus(int getPots)
        {
            return getPots == 1 ? localizer["Gain"] : "";
        }

        #endregion Converter
    }
}