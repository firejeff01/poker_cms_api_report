using System.Text.Json.Serialization;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLogDetail
{
    public class Seat
    {
        /// <summary>
        /// 代理編號
        /// </summary>
        public required string AgentName { get; set; }

        /// <summary>
        /// 座位 id
        /// </summary>
        public required int SeatId { get; set; }

        /// <summary>
        /// 暱稱
        /// </summary>
        /// <value>
        public required string Nickname { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>
        public required long ClientUid { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        public required string Card { get; set; }

        /// <summary>
        /// IP
        /// </summary>
        public required string Ip { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        public required string GoldAdd { get; set; }

        /// <summary>
        /// 貢獻度
        /// </summary>
        public required string ContributionRatio { get; set; }
    }
}