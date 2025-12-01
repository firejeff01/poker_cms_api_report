using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Report.Api.Models.Api.Response.RoundSeatLog
{
    public class RoundSeatLogPDFContent
    {
        /// <summary>
        /// 代理編號
        /// </summary>

        [PDFColumn(name: "AgentName", sort: 0)]
        public string AgentName { get; set; }

        /// <summary>
        /// 帳戶編號
        /// </summary>

        [PDFColumn(name: "ClientUid", sort: 1)]
        public string ClientUid { get; set; }

        /// <summary>
        /// IP
        /// </summary>
        [PDFColumn(name: "account", sort: 2)]
        public string Account { get; set; }

        /// <summary>
        /// 帳戶暱稱
        /// </summary>

        [PDFColumn(name: "Nickname", sort: 3)]
        public string Nickname { get; set; }

        /// <summary>
        /// 牌桌號 (房桌號)
        /// </summary>
        [PDFColumn(name: "TableId", sort: 4)]
        public int TableId { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [PDFColumn(name: "RoundId", sort: 5)]
        public string RoundId { get; set; }

        /// <summary>
        /// 牌局結束時間
        /// </summary>
        [PDFColumn(name: "RoundEndTime", sort: 6)]
        public string RoundEndTime { get; set; }

        /// <summary>
        /// 例如 公海-公共桌
        /// </summary>
        [PDFColumn(name: "RoundBelong", sort: 7)]
        public string RoundBelong { get; set; }

        /// <summary>
        /// 玩法
        /// </summary>
        [PDFColumn(name: "GameType", sort: 8)]
        public string GameType { get; set; }

        /// <summary>
        /// 手牌
        /// </summary>
        [PDFColumn(name: "Card", sort: 9, PDFColumType.Image)]
        public List<string> Card { get; set; }

        /// <summary>
        /// 公牌1
        /// </summary>
        [PDFColumn(name: "BoardCard", sort: 10, PDFColumType.Image)]
        public List<string> BoardCard0 { get; set; }

        /// <summary>
        /// 公牌2
        /// </summary>
        [PDFColumn(name: "BoardCard", sort: 11, PDFColumType.Image, isHideForEmpty: true)]
        public List<string> BoardCard1 { get; set; }

        /// <summary>
        /// 公牌3
        /// </summary>
        [PDFColumn(name: "BoardCard", sort: 12, PDFColumType.Image, isHideForEmpty: true)]
        public List<string> BoardCard2 { get; set; }

        /// <summary>
        /// AF
        /// </summary>
        [PDFColumn(name: "AF", sort: 13)]
        public string AF { get; set; }

        /// <summary>
        /// 初始玩家餘額
        /// </summary>
        [PDFColumn(name: "GoldOld", sort: 14)]
        public string GoldOld { get; set; }

        /// <summary>
        /// 最終玩家餘額
        /// </summary>
        [PDFColumn(name: "GoldNew", sort: 15)]
        public string GoldNew { get; set; }

        /// <summary>
        /// 池底總額
        /// </summary>
        [PDFColumn(name: "PotsAllGold", sort: 16)]
        public string PotsAllGold { get; set; }

        /// <summary>
        /// 玩家輸贏
        /// </summary>
        [PDFColumn(name: "GoldAdd", sort: 17)]
        public string GoldAdd { get; set; }

        /// <summary>
        /// 貢獻度百分比
        /// </summary>
        [PDFColumn(name: "ContributionRatio", sort: 18)]
        public string ContributionRatio { get; set; }

        /// <summary>
        /// 貨幣類型
        /// </summary>
        [PDFColumn(name: "GoldType", sort: 30)]
        public string GoldType { get; set; }

        /// <summary>
        /// 抽水比例
        /// </summary>
        [PDFColumn(name: "Rake", sort: 31)]
        public string Rake { get; set; }

        /// <summary>
        /// 抽水
        /// </summary>
        [PDFColumn(name: "RakeGold", sort: 32)]
        public string RakeGold { get; set; }

        /// <summary>
        /// 牌局總抽水
        /// </summary>
        [PDFColumn(name: "Round Rake Gold", sort: 33)]
        public string RoundRakeGold { get; set; }

        /// <summary>
        /// EV 提現
        /// </summary>
        [PDFColumn(name: "EvGold", sort: 34)]
        public decimal BuyEvGold { get; set; }

        /// <summary>
        /// IP
        /// </summary>
        [PDFColumn(name: "ip", sort: 35)]
        public string Ip { get; set; }
    }
}