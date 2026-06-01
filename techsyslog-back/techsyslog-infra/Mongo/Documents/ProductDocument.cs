using MongoDB.Bson.Serialization.Attributes;

namespace Techsyslog.Infra.Mongo.Documents;
public sealed class ProductDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string Ean { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public int Stock { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}