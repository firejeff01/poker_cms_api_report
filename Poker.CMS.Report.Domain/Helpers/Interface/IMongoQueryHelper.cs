using MongoDB.Driver;
using Poker.CMS.Report.Domain.DTOs.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface;

namespace Poker.CMS.Report.Domain.Helpers.Interface
{
    /// <summary>
    /// IFindFluent 用的排序分頁
    /// </summary>
    /// <typeparam name="DbModel">The type of the b model.</typeparam>
    public interface IMongoQueryHelper<DbModel>
    {
        IFindFluent<DbModel, DbModel> Page(IFindFluent<DbModel, DbModel> find, ISortable filter);

        IFindFluent<DbModel, DbModel> Sort(IFindFluent<DbModel, DbModel> find, ISortable filter);
    }
}