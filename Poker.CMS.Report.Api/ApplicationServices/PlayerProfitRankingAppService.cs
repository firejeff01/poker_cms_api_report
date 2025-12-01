using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.PlayerProfitRanking;
using Poker.CMS.Report.Api.Models.Api.Response.PlayerProfitRanking;
using Filter = Poker.CMS.Report.Domain.DTOs.PlayerProfitRanking.Filter;
using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Microsoft.Extensions.Localization;
using Poker.CMS.Report.Api.Services.Interface;
using MongoDB.Driver.Linq;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Report.Shared.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using Poker.CMS.Report.Domain.DTOs.PlayerProfitRanking;
using Poker.CMS.Report.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Common.Helpers;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class PlayerProfitRankingAppService: IPlayerProfitRankingAppService
    {
        private readonly IMongoDbRepository _mongoRepo;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IRequestContext _requestContext;
        private readonly IExcelService<QueryPlayerProfitRankingExcel, PlayerProfitRanking> _excelService;
        private readonly IAccountRepository _accountRepo;
        private readonly int MaxExportRows;
        private readonly int MaxRowsPerSheet;


        public PlayerProfitRankingAppService(
            IMongoDbRepository mongoRepo,
            IMapper mapper, 
            IStringLocalizer localizer, 
            IRequestContext requestContext,
            IOptions<ExcelSettings> excelSettings,
            IExcelService<QueryPlayerProfitRankingExcel, PlayerProfitRanking> excelService,
            IAccountRepository accountRepo
        ) : base() {
            _mongoRepo = mongoRepo;
            _mapper = mapper;
            _localizer = localizer;
            _requestContext = requestContext;
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            MaxExportRows = excelSettings.Value.MaxExportRows;
            _excelService = excelService;
            _accountRepo = accountRepo;
        }

        #region List

        public async Task<PlayerProfitRankingResponse> GetListAsync(QueryPlayerProfitRanking query)
        {
            var filter = _mapper.Map<Filter>(query);
            var (totalCount, rankingList) = await GetPagedDataWithRankAsync(filter);

            int startIndex = filter.SortDTO.Start + 1;

            var response = new PlayerProfitRankingResponse
            {
                RecordsTotal = (int)totalCount,
                Data = rankingList,
                Msg = totalCount == 0 ? _localizer["No Data"] : string.Empty
            };

            return response;
        }

        private async Task<(long totalCount, List<PlayerProfitRanking> pagedList)> GetPagedDataWithRankAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<PlayerGameLogHourlySummary>();

            var matchStage = new BsonDocument("$match", new BsonDocument
            {
                { "summary_time", new BsonDocument
                    {
                        { "$gte", filter.StartDateTime },
                        { "$lte", filter.EndDateTime }
                    }
                }
            });

            var groupStage = new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$client_uid" },
                { "TotalGoldAdd", new BsonDocument("$sum", "$total_gold_add") }
            });

            var goldAddMatchStage = new BsonDocument("$match", new BsonDocument("TotalGoldAdd", new BsonDocument(filter.Type == ProfitType.Profit ? "$gt" : "$lt", 0)));

            var sortOrder = filter.Type == ProfitType.Profit ? -1 : 1;

            var facetStage = new BsonDocument("$facet", new BsonDocument
            {
                { "totalCount", new BsonArray
                    {
                        new BsonDocument("$count", "count")
                    }
                },
                { "pagedList", new BsonArray
                    {
                        new BsonDocument("$sort", new BsonDocument("TotalGoldAdd", sortOrder)),
                        new BsonDocument("$skip", filter.SortDTO.Start),
                        new BsonDocument("$limit", filter.SortDTO.Length)
                    }
                }
            });

            var pipeline = new List<BsonDocument>
            {
                matchStage,
                groupStage,
                goldAddMatchStage,
                facetStage
            };

            var result = await collection.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();

            long totalCount = result?["totalCount"].AsBsonArray.FirstOrDefault()?["count"].ToInt64() ?? 0;
            var pagedResults = result?["pagedList"].AsBsonArray.Select(x => x.AsBsonDocument).ToList() ?? new List<BsonDocument>();

            var clientUids = pagedResults
                .Where(d => d.TryGetValue("_id", out var idVal) && idVal.IsInt64)
                .Select(d => d["_id"].AsInt64)
                .Distinct()
                .ToList();

            var accounts = _accountRepo.GetListByClientUid(clientUids);
            var accountMap = accounts.ToDictionary(x => x.ClientUid, x => x);

            int startIndex = filter.SortDTO.Start + 1;

            var rankingList = pagedResults.Select((doc, i) =>
            {
                var clientUid = doc["_id"].AsInt64;
                accountMap.TryGetValue(clientUid, out var accInfo);

                var goldAdd = doc.GetValue("TotalGoldAdd", BsonNull.Value).ToDecimal();

                return new PlayerProfitRanking
                {
                    RankNumber = startIndex + i,
                    Account = accInfo?.ClientAccount ?? "",
                    StartDateTime = accInfo != null ? Formatter.GetLocalDateTime(accInfo.CreateTime) : "",
                    GoldAdd = Formatter.GetAmountValue(Convert.ToInt64(goldAdd)),
                    GoldAddPositive = goldAdd >= 0
                };
            }).ToList();

            return (totalCount, rankingList);
        }
        #endregion

        #region Excel

        /// <summary>
        /// 取得列表的 excel (v2)
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<MemoryStream> GetExcelFileAsync(QueryPlayerProfitRankingExcel query)
        {
            _requestContext.CancellationToken.ThrowIfCancellationRequested();

            var filter = _mapper.Map<Filter>(query);
            var totalCount = await GetTotalCountAsync(filter);

            if (totalCount > MaxExportRows)
                throw new BadRequestException(_localizer["excel_export_row_limit_exceeded", MaxExportRows]);

            int sheetCount = (int)Math.Ceiling(totalCount / (double)MaxRowsPerSheet);

            for (int i = 0; i < sheetCount; i++)
            {
                _requestContext.CancellationToken.ThrowIfCancellationRequested();

                filter.SortDTO.Start = i * MaxRowsPerSheet;
                filter.SortDTO.Length = MaxRowsPerSheet;

                var (_, pagedList) = await GetPagedDataWithRankAsync(filter);

                if (pagedList.Any())
                    _excelService.AddSheet(query, pagedList, $"Data{i + 1}", (worksheet, startRow) =>
                    {
                        worksheet.Cells[startRow, 1].Value = _localizer["query_time"];
                        worksheet.Cells[startRow, 2].Value = DateTime.UtcNow.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");

                        worksheet.Cells[startRow + 1, 1].Value = _localizer["query_time_range"];
                        worksheet.Cells[startRow + 1, 2].Value = $"{query.StartDateTime:yyyy-MM-dd HH:mm:ss} ~ {query.EndDateTime:yyyy-MM-dd HH:mm:ss}";
                        return 2;
                    });
            }

            return _excelService.GetExcelStream();
        }

        private async Task<long> GetTotalCountAsync(Filter filter)
        {
            var collection = _mongoRepo.GetCollection<PlayerGameLogHourlySummary>();

            var matchStage = new BsonDocument("$match", new BsonDocument
            {
                { "summary_time", new BsonDocument
                    {
                        { "$gte", filter.StartDateTime },
                        { "$lte", filter.EndDateTime }
                    }
                }
            });

            var groupStage = new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$client_uid" },
                { "TotalGoldAdd", new BsonDocument("$sum", "$total_gold_add") }
            });

            var goldAddFilter = new BsonDocument("$match", new BsonDocument("TotalGoldAdd",
                new BsonDocument(filter.Type == ProfitType.Profit ? "$gt" : "$lt", 0)));

            var pipeline = new List<BsonDocument>
            {
                matchStage,
                groupStage,
                goldAddFilter,
                new BsonDocument("$count", "Total")
            };

            var result = await collection.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
            return result?.GetValue("Total", 0).ToInt64() ?? 0;
        }
        #endregion Excel

    }
}
