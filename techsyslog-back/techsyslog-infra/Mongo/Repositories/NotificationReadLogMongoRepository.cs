using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;
using Techsyslog.Infra.Mongo.Documents;
using Techsyslog.Infra.Mongo.Mappings;

namespace Techsyslog.Infra.Mongo.Repositories;
public sealed class NotificationReadLogMongoRepository(IMongoDatabase database, IOptions<MongoSettings> settings) : INotificationReadLogRepository
{
    private readonly IMongoCollection<NotificationReadLogDocument> _collection = database.GetCollection<NotificationReadLogDocument>(settings.Value.NotificationReadLogsCollection);
    public async Task<bool> ExistsAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken) =>
    await _collection.Find(x => x.UserId == userId && x.NotificationId == notificationId)
        .AnyAsync(cancellationToken);
    public async Task<IReadOnlyList<Guid>> GetReadNotificationIdsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var docs = await _collection.Find(x => x.UserId == userId).ToListAsync(cancellationToken);
        return [.. docs.Select(x => x.NotificationId)];
    }
    public async Task AddAsync(NotificationReadLog readLog, CancellationToken cancellationToken) =>
        await _collection.InsertOneAsync(DocumentMapper.ToDocument(readLog), cancellationToken: cancellationToken);
}