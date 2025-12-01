using MongoDB.Driver;

namespace Poker.CMS.Report.Infrastructure
{
    public class MongoIndexHelper
    {
        public static async Task EnsureIndexesAsync<TDocument>(
           IMongoCollection<TDocument> collection,
           IEnumerable<CreateIndexModel<TDocument>> indexModels) where TDocument : class
        {
            var existingIndexes = await (await collection.Indexes.ListAsync()).ToListAsync();
            var existingNames = existingIndexes.Select(i => i["name"].AsString).ToHashSet();

            var newIndexes = indexModels
                .Where(i => !string.IsNullOrEmpty(i.Options?.Name))
                .Where(i => !existingNames.Contains(i.Options.Name!))
                .ToList();

            if (newIndexes.Any())
            {
                await collection.Indexes.CreateManyAsync(newIndexes);
            }
        }
    }
}