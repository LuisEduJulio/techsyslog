using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;
using Techsyslog.Infra.Mongo.Documents;
using Techsyslog.Infra.Mongo.Mappings;

namespace Techsyslog.Infra.Mongo.Repositories;
public sealed class UserMongoRepository(IMongoDatabase database, IOptions<MongoSettings> settings) : IUserRepository
{
    private readonly IMongoCollection<UserDocument> _collection = database.GetCollection<UserDocument>(settings.Value.UsersCollection);
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var doc = await _collection.Find(x => x.Email == email).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DocumentMapper.ToDomain(doc);
    }
    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken) =>
        await _collection.Find(x => x.Email == email).AnyAsync(cancellationToken);
    public async Task AddAsync(User user, CancellationToken cancellationToken) =>
    await _collection.InsertOneAsync(DocumentMapper.ToDocument(user), cancellationToken: cancellationToken);
}