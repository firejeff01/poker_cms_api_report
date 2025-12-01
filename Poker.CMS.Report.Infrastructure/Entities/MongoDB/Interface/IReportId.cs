using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Poker.CMS.Report.Infrastructure.Entities.MongoDB.Interface
{
    public interface IReportId
    {
        [BsonId]
        public ObjectId Id { get; set; }
    }
}
