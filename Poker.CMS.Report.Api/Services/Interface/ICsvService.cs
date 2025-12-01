using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Poker.CMS.Report.Api.Services.Interface
{
    public interface ICsvService<TModel>
    {
        Task<byte[]> GetCsvZipFileAsync(IEnumerable<TModel> data, string fileNamePrefix, Func<IStringLocalizer, TModel, object[]> rowSelector, string[] headers
);
    }
}
