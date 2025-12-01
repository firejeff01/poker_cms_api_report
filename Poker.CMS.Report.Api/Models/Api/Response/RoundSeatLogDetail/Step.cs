using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLogDetail
{
    public class Step
    {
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
        /// 動作 (例如:下小盲注,全押, 蓋牌)
        /// </summary>
        public required string Action { get; set; }

        /// <summary>
        /// cause
        /// </summary>
        public required GoldCause Cause { get; set; }

        /// <summary>
        /// 玩家帳變
        /// </summary>
        public required string GoldAdd { get; set; }

        /// <summary>
        /// 最大牌型, 只有 cause = 4 結算才有值
        /// </summary>
        public string? MaxCardType { get; set; }

        /// <summary>
        /// 最大牌面0, 只有 cause = 4 結算才有值
        /// </summary>
        public string? MaxCard0 { get; set; }

        /// <summary>
        /// 最大牌面1, 只有 cause = 4 結算才有值
        /// </summary>
        public string? MaxCard1 { get; set; }

        /// <summary>
        /// 最大牌面2, 只有 cause = 4 結算才有值
        /// </summary>
        public string? MaxCard2 { get; set; }

        /// <summary>
        /// 贏家贏得的獎金, 只有 cause = 4 結算才有值
        /// </summary>
        public string? PotAmount { get; set; }

        /// <summary>
        /// 玩家贏得的 主池/邊池的名稱, 只有 cause = 4 結算才有值
        /// </summary>
        public string? PotName { get; set; }

        /// <summary>
        /// 是否為下大盲注的玩家
        /// </summary>
        public required bool IsBb { get; set; }

        /// <summary>
        /// 是否為下小盲注的玩家
        /// </summary>
        public required bool IsSb { get; set; }
    }
}
