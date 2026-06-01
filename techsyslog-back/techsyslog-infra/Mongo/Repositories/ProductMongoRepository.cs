using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;
using Techsyslog.Infra.Mongo.Documents;
using Techsyslog.Infra.Mongo.Mappings;

namespace Techsyslog.Infra.Mongo.Repositories;
public sealed class ProductMongoRepository(IMongoDatabase database, IOptions<MongoSettings> settings)
    : IProductRepository
{
    private readonly IMongoCollection<ProductDocument> _collection =
        database.GetCollection<ProductDocument>(settings.Value.ProductsCollection);
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DocumentMapper.ToDomain(doc);
    }
    public async Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken)
    {
        var doc = await _collection.Find(x => x.Ean == ean).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DocumentMapper.ToDomain(doc);
    }
    public async Task<bool> ExistsByEanAsync(string ean, CancellationToken cancellationToken) =>
        await _collection.Find(x => x.Ean == ean).AnyAsync(cancellationToken);
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken)
    {
        var docs = await _collection.Find(FilterDefinition<ProductDocument>.Empty)
            .SortByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return docs.Select(DocumentMapper.ToDomain).ToList();
    }
    public async Task<(IReadOnlyList<Product> Items, int Total)> SearchAsync(
        string? search, int skip, int take, CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(search)
            ? FilterDefinition<ProductDocument>.Empty
            : Builders<ProductDocument>.Filter.Or(
                Builders<ProductDocument>.Filter.Regex(x => x.Name, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                Builders<ProductDocument>.Filter.Regex(x => x.Ean, new MongoDB.Bson.BsonRegularExpression(search, "i")));

        var total = (int)await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var docs = await _collection.Find(filter)
            .SortBy(x => x.Name)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);

        return (docs.Select(DocumentMapper.ToDomain).ToList(), total);
    }
    public async Task AddAsync(Product product, CancellationToken cancellationToken) =>
        await _collection.InsertOneAsync(DocumentMapper.ToDocument(product), cancellationToken: cancellationToken);
    public async Task UpdateAsync(Product product, CancellationToken cancellationToken) =>
    await _collection.ReplaceOneAsync(
        x => x.Id == product.Id,
        DocumentMapper.ToDocument(product),
        cancellationToken: cancellationToken);
}