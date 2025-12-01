using Poker.CMS.Common.Attributes;

namespace Poker.CMS.Report.Api.Models.Api.Response.PlayerTransfer
{
    public class PlayerTransferPDFContent : PlayerTransfer
    {
        /// <summary>
        /// 存提金額
        /// </summary>
        [PDFColumn(name: "gold_add", sort: 4)]
        public string GoldAdd { get; set; }

        /// <summary>
        /// 存提款前餘額
        /// </summary>
        [PDFColumn(name: "gold_old", sort: 7)]
        public string GoldOld { get; set; }

        /// <summary>
        /// 存提款後餘額
        /// </summary>
        [PDFColumn(name: "gold_new", sort: 8)]
        public string GoldNew { get; set; }
    }
}