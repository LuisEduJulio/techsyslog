using MongoDB.Bson.Serialization.Attributes;

namespace Techsyslog.Infra.Mongo.Documents;
public sealed class UserDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}