using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Api.Models.Api.Request.EVCashoutLog;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request.AgentProfit;
using Poker.CMS.Report.Api.Models.Api.Request.HostProfitLog;
using Poker.CMS.Report.Api.Models.Api.Request.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Request.StoreTradeLog;
using Poker.CMS.Report.Api.Models.Api.Response.EVCashoutLog;
using Poker.CMS.Report.Api.Models.Api.Response.HostProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog;
using Poker.CMS.Report.Api.Models.Api.Response.StoreTradeLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Agent
{
    /// <summary>
    /// 代理商專用 (小C專用)
    /// </summary>
    [Route("v1/agent")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "agentv1")]
    public class AgentController(
        IRoundSeatLogAppService roundSeatLogAppService,
        IHostProfitLogAppService masterProfitLogAppService,
        IEVCashoutLogAppService evCashoutAppService,
        IAgentProfitOldAppService agentProfitAppService,
        IStoreTradeLogAppService shopService) : ControllerBase
    {
        private readonly IRoundSeatLogAppService _roundSeatLogAppService = roundSeatLogAppService;
        private readonly IHostProfitLogAppService _masterProfitLogAppService = masterProfitLogAppService;
        private readonly IEVCashoutLogAppService _evCashoutAppService = evCashoutAppService;
        private readonly IAgentProfitOldAppService _agentProfitAppService = agentProfitAppService;
        private readonly IStoreTradeLogAppService _shopService = shopService;

        /// <summary>
        /// 取得牌局座位記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_game_round_seat_log")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(RoundSeatLogResponseForAgent))]
        public async Task<ActionResult> GetRoundSeatLog([FromQuery] QueryRoundSeatLogForAgent query)
        {
            var data = await _roundSeatLogAppService.GetListForAgent(query);
            return Ok(data);
        }

        /// <summary>
        /// 取得房主分成記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("get_game_host_profit")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(HostProfitLogResponseForAgent))]
        public async Task<ActionResult> GetMasterProfit([FromQuery] QueryHostProfitLogForAgent query)
        {
            var data = await _masterProfitLogAppService.GetListForAgent(query);

            return Ok(data);
        }

        /// <summary>
        /// 取得房主分成彙總記錄
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet("get_game_host_profit_summary")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(HostProfitLogSummaryForAgent))]
        public async Task<ActionResult> GetMasterProfitSummary([FromQuery] QueryHostProfitLogForAgent query)
        {
            var data = await _masterProfitLogAppService.GetSummaryListForAgent(query);

            return Ok(data);
        }

        /// <summary>
        /// 取得EV返現記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_game_ev_log")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(EVCashoutLogResponseForAgent))]
        public async Task<ActionResult> GetEVLog([FromQuery] QueryEVCashoutLogForAgent query)
        {
            var data = await _evCashoutAppService.GetListForAgent(query);

            return Ok(data);
        }

        /// <summary>
        /// 取得代理盈虧
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_agent_ev_earnings")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(RoundSeatLogResponseForAgent))]
        public async Task<ActionResult> GetAgentProfit([FromQuery] QueryAgentProfitForAgent query)
        {
            var data = await _agentProfitAppService.GetListForAgentAsync(query);
            return Ok(data);
        }

        /// <summary>
        /// 取得商城交易記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_shop_earnings")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(StoreTradeLogResponseForAgent))]
        public async Task<ActionResult<StoreTradeLogResponseForAgent>> GetList([FromQuery] QueryStoreTradeLogForAgent query)
        {
            var data = await _shopService.GetListForAgent(query);

            return Ok(data);
        }
    }
}