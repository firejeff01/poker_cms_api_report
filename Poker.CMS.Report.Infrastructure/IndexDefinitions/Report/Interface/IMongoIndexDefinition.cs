namespace Poker.CMS.Report.Infrastructure.IndexDefinitions.Report.Interface
{
    public interface IMongoIndexDefinition
    {
        Task EnsureIndexesAsync();
    }
}