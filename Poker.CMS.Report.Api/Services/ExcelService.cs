using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Exceptions;
using Poker.CMS.Report.Api.Attributes;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Services.Interface;
using Poker.CMS.Report.Shared.Settings;
using System.Reflection;

namespace Poker.CMS.Report.Api.Services
{
    /// <summary>
    /// 產生報表 excel 檔案
    /// </summary>
    /// <typeparam name="TExcelQuery">The type of the excel query.</typeparam>
    /// <typeparam name="TExcelModel">The type of the excel model.</typeparam>
    /// <seealso cref="IExcelService{TExcelQuery,TExcelModel}" />
    public class ExcelService<TExcelQuery, TExcelModel> : IExcelService<TExcelQuery, TExcelModel>
    {
        private readonly IRequestContext _requestContext;
        private IStringLocalizer _localizer;
        private ExcelPackage _package;
        private readonly int MaxRowsPerSheet;

        public ExcelService(
            IOptions<ExcelSettings> excelSettings, 
            IStringLocalizer localizer,
            IRequestContext requestContext)
        {
            _requestContext = requestContext;
            _localizer = localizer;
            _package = new ExcelPackage();
            MaxRowsPerSheet = excelSettings.Value.MaxRowsPerSheet;
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        }

        public MemoryStream GetExcelStream()
        {
            var stream = new MemoryStream();
            _package.SaveAs(stream);
            stream.Position = 0;
            return stream;
        }

        public void AddSheet(IQueryExcel query, IEnumerable<TExcelModel> data, string sheetName, Func<ExcelWorksheet, int, int>? writeQueryInfoFunc = null)
        {
            var worksheet = _package.Workbook.Worksheets.Add(sheetName);

            int currentRow = 1;

            if (writeQueryInfoFunc != null)
            {
                int linesUsed = writeQueryInfoFunc(worksheet, currentRow);
                currentRow += linesUsed;
            }

            var headers = GetExcelHeaders(query, data);

            WriteExcelHeaders(worksheet, headers, startRow: currentRow);
            worksheet.Cells[currentRow, 1, currentRow, headers.Count].Style.Font.Bold = true;
            worksheet.Cells[currentRow, 1, currentRow, headers.Count].AutoFitColumns();

            WriteExcelRows(worksheet, data, headers, startRow: currentRow + 1);
        }

        private List<ExcelHeaderInfo> GetExcelHeaders<TExcelModel>(IQueryExcel query, IEnumerable<TExcelModel> data)
        {
            // 1) figure out the type to scan – if TExcelModel is an interface you can
            //    fall back to the runtime type of the first item:
            var modelType = typeof(TExcelModel);
            if (modelType.IsInterface && data?.Any() == true)
            {
                modelType = data.First().GetType();
            }

            // 2) Build a type inheritance chain (from the base class to the derived class)
            var typeHierarchy = new List<Type>();
            var currentType = modelType;
            while (currentType != null && currentType != typeof(object))
            {
                typeHierarchy.Insert(0, currentType);
                currentType = currentType.BaseType;
            }

            // 3) scan all public instance properties for your [Excel] attribute
            var allPropsWithAttr = typeHierarchy
                .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                .Select(p => new
                {
                    Prop = p,
                    Attr = p.GetCustomAttribute<Excel>()
                })
                .Where(x => x.Attr != null)
                .OrderBy(x => x.Attr.Sort)
                .ToList();

            var headers = allPropsWithAttr
                .Select(x => new ExcelHeaderInfo
                {
                    Property = x.Prop,
                    LocalizedKey = _localizer[x.Attr.Key].Value,
                    JsonPropertyName = x.Attr.ExcelTitle
                })
                .ToList();

            if (!string.IsNullOrEmpty(query.ExcelTitle))
            {
                var titleList = query.ExcelTitle.Split(',').Select(t => t.Trim()).ToList();

                // Filter selected columns
                headers = headers
                    .Where(x => titleList.Contains(x.JsonPropertyName))
                    .ToList();
            }
            return headers;
        }

        private void WriteExcelHeaders(ExcelWorksheet worksheet, List<ExcelHeaderInfo> headers, int startRow = 1)
        {
            for (int i = 0; i < headers.Count; i++)
            {
                worksheet.Cells[startRow, i + 1].Value = headers[i].LocalizedKey;
            }
        }

        private void WriteExcelRows(ExcelWorksheet worksheet, IEnumerable<TExcelModel> data, List<ExcelHeaderInfo> headers, int startRow = 2)
        {
            var dataArray = data.Select(item =>
                headers.Select(h => h.Property.GetValue(item)).ToArray()
            ).ToArray();

            worksheet.Cells[startRow, 1].LoadFromArrays(dataArray); // 一次寫入
        }

        private class ExcelHeaderInfo
        {
            public PropertyInfo Property { get; set; }

            public string LocalizedKey { get; set; }

            public string JsonPropertyName { get; set; }
        }
    }
}