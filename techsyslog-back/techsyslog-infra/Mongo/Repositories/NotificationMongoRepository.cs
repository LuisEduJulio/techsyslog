using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;
using Techsyslog.Infra.Mongo.Documents;
using Techsyslog.Infra.Mongo.Mappings;

namespace Techsyslog.Infra.Mongo.Repositories;
public sealed class NotificationMongoRepository(IMongoDatabase database, IOptions<MongoSettings> settings) : INotificationRepository
{
    private readonly IMongoCollection<NotificationDocument> _collection =
        database.GetCollection<NotificationDocument>(settings.Value.NotificationsCollection);
    private readonly IMongoCollection<NotificationReadLogDocument> _readLogs =
        database.GetCollection<NotificationReadLogDocument>(settings.Value.NotificationReadLogsCollection);
    public async Task<IReadOnlyList<Notification>> GetAllAsync(CancellationToken cancellationToken)
    {
        var docs = await _collection.Find(FilterDefinition<NotificationDocument>.Empty)
            .SortByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return [.. docs.Select(DocumentMapper.ToDomain)];
    }
    public async Task<int> CountUnreadForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var readIds = await _readLogs
            .Find(x => x.UserId == userId)
            .Project(x => x.NotificationId)
            .ToListAsync(cancellationToken);

        if (readIds.Count == 0)
        {
            return (int)await _collection.CountDocumentsAsync(
                FilterDefinition<NotificationDocument>.Empty, cancellationToken: cancellationToken);
        }

        var filter = Builders<NotificationDocument>.Filter.Nin(x => x.Id, readIds);
        return (int)await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
    }
    public async Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DocumentMapper.ToDomain(doc);
    }
    public async Task AddAsync(Notification notification, CancellationToken cancellationToken) =>
        await _collection.InsertOneAsync(DocumentMapper.ToDocument(notification), cancellationToken: cancellationToken);
}