using Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog;

namespace Poker.CMS.Report.Api.ApplicationServices.Interface;

/// <summary>
/// 牌局座位記錄的應用服務
/// </summary>
public interface IRoundSeatLogAppService
{
    /// <summary>
    /// 取得列表的 excel 資料  (V2)
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    Task<MemoryStream> GetExcelFileAsync(QueryRoundSeatLogExcel query);

    /// <summary>
    /// 取得清單與彙總 (V2)
    /// </summary>
    /// <param name="query">The query.</param>
    /// <returns></returns>
    Task<RoundSeatLogResponse> GetListAsync(QueryRoundSeatLog query);

    /// <summary>
    /// 取得清單與彙總 (代理商)
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    Task<Models.Api.Response.RoundSeatLog.RoundSeatLogResponseForAgent> GetListForAgent(QueryRoundSeatLogForAgent query);

    /// <summary>
    /// 取得PDF檔案
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<byte[]> GetPDF(string id);

    /// <summary>
    /// 搬資料到 mongodb
    /// </summary>
    /// <param name="endTime">搬到這時間的資料為止</param>
    /// <returns></returns>
    Task<long> Migrate(DateTime endTime);

    /// <summary>
    /// 更新上個月的彙總
    /// </summary>
    Task UpdateSummaryLastMonthAsync();

    /// <summary>
    /// 更新上週的彙總
    /// </summary>
    Task UpdateSummaryLastWeekAsync();

    /// <summary>
    /// 更新昨日彙總
    /// </summary>
    Task UpdateSummaryYesterdayAsync();

    /// <summary>
    /// 取得牌局明細
    /// </summary>
    Task<BaseResponseGeneric<Models.Api.Response.RoundSeatLogDetail.Main>> GetDetailAsync(string roundId);
}