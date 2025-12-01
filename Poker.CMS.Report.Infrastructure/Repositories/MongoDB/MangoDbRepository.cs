using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Poker.CMS.Common.Extensions;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;
using Poker.CMS.Report.Shared.Settings;


namespace Poker.CMS.Report.Infrastructure.Repositories.MongoDB
{
    public class MongoDbRepository : IMongoDbRepository
    {
        private readonly IMongoDatabase _database;

        public MongoDbRepository(IOptions<ConnectionStrings> config)
        {
            var client = new MongoClient(config.Value.MongoDB.PokerCMS);
            _database = client.GetDatabase("poker_cms");
        }

        public IMongoCollection<T> GetCollection<T>(string collectionName)
        {
            return _database.GetCollection<T>(collectionName).WithWriteConcern(WriteConcern.WMajority);
        }


        public IMongoCollection<T> GetCollection<T>()
        {
            var collectionName = MongoCollectionExtensions.GetCollectionName<T>();
            return _database.GetCollection<T>(collectionName).WithWriteConcern(WriteConcern.WMajority);
        }

        public IMongoCollection<T> GetHistoryCollection<T>()
        {
            var collectionName = MongoCollectionExtensions.GetCollectionName<T>();
            return _database.GetCollection<T>($"{collectionName}_his").WithWriteConcern(WriteConcern.WMajority);
        }
    }
}
