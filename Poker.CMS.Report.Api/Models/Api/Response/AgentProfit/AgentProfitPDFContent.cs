using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Report.Api.Models.Api.Response.AgentProfit
{
    public class AgentProfitPDFContent
    {
        /// <summary>
        /// 總代理編號
        /// 例如 PM01
        /// </summary>
        [PDFColumn(name: "GaName", sort: 0)]
        public string GaName { get; set; }

        /// <summary>
        /// 總代理公司名稱
        /// 例如 PokerMarsGA
        /// </summary>
        [PDFColumn(name: "GaCompanyName", sort: 1)]
        public string GaCompanyName { get; set; }

        /// <summary>
        /// 代理編號
        /// 例如 PM0100001
        /// </summary>
        [PDFColumn(name: "AgentName", sort: 2)]
        public string AgentName { get; set; }

        /// <summary>
        /// 代理名稱
        /// </summary>
        [PDFColumn(name: "CompanyName", sort: 3)]
        public string CompanyName { get; set; }

        /// <summary>
        /// 牌局編號
        /// </summary>
        [PDFColumn(name: "RoundId", sort: 4)]
        public string RoundId { get; set; }

        /// <summary>
        /// 代理商玩家編號 (只有EV反現才有這個資料，遊戲抽成是"--")
        /// </summary>
        [PDFColumn(name: "account", sort: 5)]
        public string Account { get; set; }

        /// <summary>
        /// 分成前收益
        /// </summary>
        [PDFColumn(name: "Agent Gold Before Split", sort: 5)]
        public string SplitGold { get; set; }

        /// <summary>
        /// 分成比例
        /// </summary>
        [PDFColumn(name: "IncomeSplit", sort: 7)]
        public string IncomeSplit { get; set; }

        /// <summary>
        /// 收益/支出類型
        /// </summary>
        [PDFColumn(name: "IncomeType", sort: 8)]
        public string IncomeType { get; set; }

        /// <summary>
        /// 代理(分成後)收益金額
        /// </summary>
        [PDFColumn(name: "SplitGold", sort: 9)]
        public string AgentSplitGold { get; set; }

        /// <summary>
        /// 代理(分成後)支出金額
        /// </summary>
        [PDFColumn(name: "SplitGoldDel", sort: 10)]
        public string AgentSplitGoldDel { get; set; }

        /// <summary>
        /// 1 = 美元
        /// </summary>
        [PDFColumn(name: "GoldType", sort: 11)]
        public string GoldTypeString { get; set; }

        /// <summary>
        /// 收益支出所屬
        /// </summary>
        [PDFColumn(name: "Income Type Belong", sort: 12)]
        public string RoundBelong { get; set; }

        /// <summary>
        /// 結算狀態
        /// </summary>
        [PDFColumn(name: "settlement_status", sort: 13)]
        public string SettlementStatusName { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [PDFColumn(name: "CreateTime", sort: 14)]
        public string CreateTime { get; set; }
    }
}