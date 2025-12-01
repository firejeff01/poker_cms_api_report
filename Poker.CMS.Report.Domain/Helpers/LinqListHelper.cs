using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Helpers.Interface;
using System.Linq.Dynamic.Core;

namespace Poker.CMS.Report.Domain.Helpers
{
    public class LinqListHelper<TQueryModel, TApiResponse> : ILinqListHelper<TQueryModel, TApiResponse>
    {
        public IQueryable<TQueryModel> Sort(IQueryable<TQueryModel> query, ISortable filter)
        {
            if (!string.IsNullOrEmpty(filter.Sort))
            {
                if (filter.SortDir == SortDir.Ascending)
                {
                    query = query.OrderBy(filter.Sort);
                }
                else
                {
                    query = query.OrderBy(filter.Sort + " desc");
                }
            }

            return query;
        }

        public IQueryable<TQueryModel> Page(IQueryable<TQueryModel> query, ISortable filter)
        {
            return query
                    .Skip(filter.Start)
                    .Take(filter.Length);
        }
    }
}