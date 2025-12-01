using Microsoft.AspNetCore.Mvc;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Request.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Request.CupPlayerProfit;
using Poker.CMS.Report.Api.Models.Api.Request.ProfitLog;
using Poker.CMS.Report.Api.Models.Api.Response.BetLog;
using Poker.CMS.Report.Api.Models.Api.Response.CupAgentProfit;
using Poker.CMS.Report.Api.Models.Api.Response.CupPlayerProfit;
using Poker.CMS.Report.Api.Models.Api.Response.ProfitLog;
using Swashbuckle.AspNetCore.Annotations;

namespace Poker.CMS.Report.Api.Controllers.Agent.V2
{
    /// <summary>
    /// 代理商專用 (小C專用) V2
    /// </summary>
    /// 
    [Route("v2/agent")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "agentv2")]
    public class AgentController : ControllerBase
    {
        private readonly IBetLogAppService _betLogAppService;
        private readonly IProfitLogAppService _profitLogAppService;
        private readonly ICupAgentProfitAppService _cupAgentProfitAppService;
        private readonly ICupPlayerProfitAppService _cupPlayerProfitAppService;

        public AgentController(IBetLogAppService betLogAppService, IProfitLogAppService profitLogAppService, ICupAgentProfitAppService cupAgentProfitAppService, ICupPlayerProfitAppService cupPlayerProfitAppService)
        {
            _betLogAppService = betLogAppService;
            _profitLogAppService = profitLogAppService;
            _cupAgentProfitAppService = cupAgentProfitAppService;
            _cupPlayerProfitAppService = cupPlayerProfitAppService;
        }

        /// <summary>
        /// 取得玩家投注記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_bet_log")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(BetLogResponseForAgent))]
        public async Task<ActionResult<BetLogResponseForAgent>> GetBetLog([FromQuery] AgentQueryBase query)
        {
            var data = await _betLogAppService.GetListForAgent(query);
            return Ok(data);
        }

        /// <summary>
        /// 取得其他營收記錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_profit_log")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(ProfitLogResponseForAgent))]
        public async Task<ActionResult<ProfitLogResponseForAgent>> GetProfitLog([FromQuery] AgentQueryBase query)
        {
            var data = await _profitLogAppService.GetListForAgent(query);
            return Ok(data);
        }

        /// <summary>
        /// 取得錦標賽賽事盈虧紀錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_cup_agent_profit_log")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(CupApiAgentProfitResponse))]
        public async Task<ActionResult<CupApiAgentProfitResponse>> GetCupAgentProfit([FromQuery] QueryApiCupAgentProfit query)
        {
            var data = await _cupAgentProfitAppService.GetApiListAsync(query);
            return Ok(data);
        }

        /// <summary>
        /// 取得錦標賽個人盈虧紀錄
        /// </summary>
        /// <returns></returns>
        [HttpGet("get_cup_player_profit_log")]
        [Produces("application/json")]
        [SwaggerResponse(200, "成功", typeof(CupApiPlayerProfitResponse))]
        public async Task<ActionResult<CupApiPlayerProfitResponse>> GetCupPlayertProfit([FromQuery] QueryApiCupPlayerProfit query)
        {
            var data = await _cupPlayerProfitAppService.GetApiListAsync(query);
            return Ok(data);
        }
    }
}
