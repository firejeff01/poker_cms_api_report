namespace Poker.CMS.Report.Api.Models.Api.Request
{
    public interface IQueryExcel
    {
        /// <summary>
        /// Excel 要匯出的欄位，傳入欄位順序的數字, 例如 0,1,2,3,4,5,6,7,8,9
        /// </summary>
        public string? ExcelTitle { get; set; }

        /// <summary>
        /// Excel 要匯出的資料 id , 例如 39585537
        /// </summary>
        public string? ExcelId { get; set; }
    }
}
