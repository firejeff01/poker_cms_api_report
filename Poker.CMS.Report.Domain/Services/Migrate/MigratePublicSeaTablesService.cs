using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Report.Domain.Services.Migrate.Interface;
using Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Poker.CMS.Report.Infrastructure.Repositories.Interface;

namespace Poker.CMS.Report.Domain.Services.Migrate
{
    public class MigratePublicSeaTablesService : IMigratePublicSeaTablesService
    {
        private readonly IMongoDbRepository _mongoDb;
        private readonly IMapper _mapper;

        public MigratePublicSeaTablesService(
            IMongoDbRepository mongoDb,
            IMapper mapper)
        {
            _mongoDb = mongoDb;
            _mapper = mapper;
        }

        public async Task MigrateAsync()
        {
            var collection = _mongoDb.GetCollection<PublicSeaTables>();

            var list = await GetMigrateListAsync();

            var bulkOps = new List<WriteModel<PublicSeaTables>>();

            foreach (var record in list)
            {
                var filter = Builders<PublicSeaTables>.Filter.And(
                    Builders<PublicSeaTables>.Filter.Eq(x => x.Id, record.Id)
                );

                var update = Builders<PublicSeaTables>.Update
                    .SetOnInsert(x => x.Pk, record.Pk)
                    .SetOnInsert(x => x.TableId, record.TableId)
                    .SetOnInsert(x => x.ServerId, record.ServerId)
                    .SetOnInsert(x => x.GaId, record.GaId)
                    .SetOnInsert(x => x.AgentId, record.AgentId);

                var updateOneModel = new UpdateOneModel<PublicSeaTables>(filter, update)
                {
                    IsUpsert = true // 如果資料不存在則插入
                };

                bulkOps.Add(updateOneModel);
            }

            if (bulkOps.Any())
            {
                await collection.BulkWriteAsync(bulkOps);
            }
        }

        public async Task<List<PublicSeaTables>> GetMigrateListAsync()
        {
            var collection = _mongoDb.GetCollection<RoundSeatLog>();

            var startOfDay = DateTime.Today;
            var endOfDay = startOfDay.AddDays(1);

            var filterBuilder = Builders<RoundSeatLog>.Filter;

            var filterDefinition = filterBuilder.And(
                filterBuilder.Gte(x => x.RoundEndTime, startOfDay),
                filterBuilder.Lt(x => x.RoundEndTime, endOfDay)
            );

            var data = await collection
                .Find(filterDefinition)
                .Project(x => new PublicSeaTables
                {
                    Pk = x.Pk,
                    TableId = x.TableId,
                    ServerId = x.ServerId,
                    GaId = x.GaId,
                    AgentId = x.AgentId
                })
                .ToListAsync();

            var uniqueData = data.GroupBy(x => new { x.TableId, x.ServerId, x.GaId, x.AgentId })
                                 .Select(g => new PublicSeaTables
                                 {
                                     Id = $"{g.Key.TableId}_{g.Key.ServerId}_{g.Key.GaId}_{g.Key.AgentId}",
                                     Pk = g.First().Pk,
                                     TableId = g.Key.TableId,
                                     ServerId = g.Key.ServerId,
                                     GaId = g.Key.GaId,
                                     AgentId = g.Key.AgentId
                                 })
                                 .ToList();

            return uniqueData;
        }
    }
}
