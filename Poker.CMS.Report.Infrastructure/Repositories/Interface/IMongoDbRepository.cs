using MongoDB.Driver;

namespace Poker.CMS.Report.Infrastructure.Repositories.Interface
{
    public interface IMongoDbRepository
    {
        IMongoCollection<T> GetCollection<T>(string collectionName);

        IMongoCollection<T> GetCollection<T>();

        IMongoCollection<T> GetHistoryCollection<T>();
    }
}