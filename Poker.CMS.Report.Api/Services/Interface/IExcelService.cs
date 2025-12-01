using OfficeOpenXml;
using Poker.CMS.Report.Api.Models.Api.Request;

namespace Poker.CMS.Report.Api.Services.Interface
{
    public interface IExcelService<TExcelQuery, TExcelModel>
    {
        //MemoryStream GetExcelFileV2(IQueryExcel query, IEnumerable<TExcelModel> data);
        MemoryStream GetExcelStream();
        void AddSheet(IQueryExcel query, IEnumerable<TExcelModel> data, string sheetName, Func<ExcelWorksheet, int, int>? writeQueryInfoFunc = null);
    }
}