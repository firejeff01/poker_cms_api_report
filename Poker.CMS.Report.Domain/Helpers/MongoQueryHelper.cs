using MongoDB.Driver;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Domain.Helpers.Interface;

namespace Poker.CMS.Report.Domain.Helpers
{
    public class MongoQueryHelper<DbModel> : IMongoQueryHelper<DbModel>
    {
        public IFindFluent<DbModel, DbModel> Sort(IFindFluent<DbModel, DbModel> find, ISortable filter)
        {
            var sortBuilder = Builders<DbModel>.Sort;
            SortDefinition<DbModel> sort = filter.Sort;

            if (!string.IsNullOrEmpty(filter.Sort))
            {
                FieldDefinition<DbModel> field = filter.Sort;

                if (filter.SortDir == SortDir.Ascending)
                {
                    sort = sortBuilder.Ascending(field);
                }
                else
                {
                    sort = sortBuilder.Descending(field);
                }
            }

            return sort != null ? find.Sort(sort) : find;
        }

        public IFindFluent<DbModel, DbModel> Page(IFindFluent<DbModel, DbModel> find, ISortable filter)
        {
            var result = find.Skip(filter.Start).Limit(filter.Length);
            return result;
        }
    }
}