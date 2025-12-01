using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface
{
    public interface IDbModel : IReportId
    {
        /// <summary>
        /// 來源 table 的 primary key
        /// </summary>
        [BsonElement("pk")]
        public long Pk { get; set; }
    }
}