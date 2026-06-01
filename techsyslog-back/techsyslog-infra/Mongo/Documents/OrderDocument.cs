using MongoDB.Bson.Serialization.Attributes;

namespace Techsyslog.Infra.Mongo.Documents;
public sealed class OrderDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string WhatsAppPhone { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public string ZipCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public List<OrderItemDocument> Items { get; set; } = [];
    public int Status { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
    [BsonElement("DeliveredAtUtc")]
    public DateTime? DeliveredAtUtc { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}