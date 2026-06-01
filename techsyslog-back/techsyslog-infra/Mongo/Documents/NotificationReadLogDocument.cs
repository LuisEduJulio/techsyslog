using MongoDB.Bson.Serialization.Attributes;

namespace Techsyslog.Infra.Mongo.Documents;
public sealed class NotificationReadLogDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid NotificationId { get; set; }
    public DateTime ReadAtUtc { get; set; }
}