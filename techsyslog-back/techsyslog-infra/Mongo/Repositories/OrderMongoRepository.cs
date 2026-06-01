using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Orders;
using Techsyslog.Domain.Repositories;
using Techsyslog.Infra.Mongo.Documents;
using Techsyslog.Infra.Mongo.Mappings;

namespace Techsyslog.Infra.Mongo.Repositories;
public sealed class OrderMongoRepository(IMongoDatabase database, IOptions<MongoSettings> settings)
    : IOrderRepository
{
    private readonly IMongoCollection<OrderDocument> _collection =
        database.GetCollection<OrderDocument>(settings.Value.OrdersCollection);
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DocumentMapper.ToDomain(doc);
    }
    public async Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken)
    {
        var doc = await _collection.Find(x => x.OrderNumber == orderNumber).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DocumentMapper.ToDomain(doc);
    }
    public async Task<bool> ExistsByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken) =>
        await _collection.Find(x => x.OrderNumber == orderNumber).AnyAsync(cancellationToken);
    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken)
    {
        var docs = await _collection.Find(FilterDefinition<OrderDocument>.Empty)
            .SortByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(DocumentMapper.ToDomain)];
    }
    public async Task<OrderCounts> GetCountsAsync(CancellationToken cancellationToken)
    {
        var total = (int)await _collection.CountDocumentsAsync(
            FilterDefinition<OrderDocument>.Empty, cancellationToken: cancellationToken);
        var pending = (int)await _collection.CountDocumentsAsync(
            x => x.Status == (int)OrderStatus.Pending, cancellationToken: cancellationToken);
        var delivered = (int)await _collection.CountDocumentsAsync(
            x => x.Status == (int)OrderStatus.Finished, cancellationToken: cancellationToken);

        return new OrderCounts(total, pending, delivered);
    }
    public async Task<(IReadOnlyList<Order> Items, int Total)> SearchAsync(
        string? search, int skip, int take, CancellationToken cancellationToken)
    {
        var statusFilter = Builders<OrderDocument>.Filter.In(
            x => x.Status,
            [(int)OrderStatus.Pending, (int)OrderStatus.InAttendance]);

        var filter = string.IsNullOrWhiteSpace(search)
            ? statusFilter
            : Builders<OrderDocument>.Filter.And(
                statusFilter,
                Builders<OrderDocument>.Filter.Regex(
                    x => x.OrderNumber,
                    new MongoDB.Bson.BsonRegularExpression(search.Trim().ToUpperInvariant(), "i")));

        var total = (int)await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var docs = await _collection.Find(filter)
            .SortByDescending(x => x.CreatedAtUtc)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);

        return ([.. docs.Select(DocumentMapper.ToDomain)], total);
    }
    public async Task<(IReadOnlyList<OrderDeliverySelectItem> Items, int Total)> ListForDeliverySelectAsync(
        string? search, int skip, int take, CancellationToken cancellationToken)
    {
        var statusFilter = Builders<OrderDocument>.Filter.In(
            x => x.Status,
            [(int)OrderStatus.Pending, (int)OrderStatus.InAttendance]);

        var filter = string.IsNullOrWhiteSpace(search)
            ? statusFilter
            : Builders<OrderDocument>.Filter.And(
                statusFilter,
                Builders<OrderDocument>.Filter.Regex(
                    x => x.OrderNumber,
                    new MongoDB.Bson.BsonRegularExpression(search.Trim().ToUpperInvariant(), "i")));

        var total = (int)await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var docs = await _collection.Find(filter)
            .SortByDescending(x => x.CreatedAtUtc)
            .Skip(skip)
            .Limit(take)
            .Project(x => new { x.Id, x.OrderNumber, x.CreatedAtUtc })
            .ToListAsync(cancellationToken);

        var items = docs
            .Select(d => new OrderDeliverySelectItem(d.Id, d.OrderNumber, d.CreatedAtUtc))
            .ToList();

        return (items, total);
    }
    public async Task AddAsync(Order order, CancellationToken cancellationToken) =>
        await _collection.InsertOneAsync(DocumentMapper.ToDocument(order), cancellationToken: cancellationToken);
    public async Task UpdateAsync(Order order, CancellationToken cancellationToken) =>
    await _collection.ReplaceOneAsync(
        x => x.Id == order.Id,
        DocumentMapper.ToDocument(order),
        cancellationToken: cancellationToken);
}