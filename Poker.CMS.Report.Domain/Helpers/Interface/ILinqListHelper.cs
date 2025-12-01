using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;

namespace Poker.CMS.Report.Domain.Helpers.Interface
{
    /// <summary>
    /// linq IQueryable 用的排序和分頁
    /// </summary>
    /// <typeparam name="QueryModel">The type of the b model.</typeparam>
    public interface ILinqListHelper<TQueryModel, TApiResponse>
    {
        IQueryable<TQueryModel> Sort(IQueryable<TQueryModel> query, ISortable filter);

        IQueryable<TQueryModel> Page(IQueryable<TQueryModel> query, ISortable filter);
    }
}