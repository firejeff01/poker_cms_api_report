using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Filters;
using Poker.CMS.Report.Api.Models.Api.Request.StoreTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Report
{
    [Route("api/report/store-trade-log")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "report")]
    [SwaggerTag("商城交易記錄")]
    [Module("store_trade_record_list")]
    [ServiceFilter(typeof(ModulePermissionFilter))]
    public class StoreTradeLogController(IStoreTradeLogAppService service) : ControllerBase
    {
        private IStoreTradeLogAppService _service = service;

        /// <summary>
        /// 取得商城交易記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("list")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(StoreTradeLogResponse))]
        public async Task<ActionResult<StoreTradeLogResponse>> GetList([FromQuery] QueryStoreTradeLog query)
        {
            var data = await _service.GetList(query);

            return Ok(data);
        }
    }
}