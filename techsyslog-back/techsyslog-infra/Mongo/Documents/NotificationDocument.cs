using MongoDB.Bson.Serialization.Attributes;

namespace Techsyslog.Infra.Mongo.Documents;
public sealed class NotificationDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public int Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}