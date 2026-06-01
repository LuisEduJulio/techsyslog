using Techsyslog.Domain.Enums;

namespace Techsyslog.Domain.Entities;
public sealed class Notification
{
    public Guid Id { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public Guid? OrderId { get; private set; }
    public string? OrderNumber { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    private Notification() { }
    public static Notification Create(
        Guid id,
        NotificationType type,
        string title,
        string message,
        Guid? orderId,
        string? orderNumber) =>
        new()
        {
            Id = id,
            Type = type,
            Title = title.Trim(),
            Message = message.Trim(),
            OrderId = orderId,
            OrderNumber = orderNumber,
            CreatedAtUtc = DateTime.UtcNow
        };
    public static Notification FromPersistence(
        Guid id,
        NotificationType type,
        string title,
        string message,
        Guid? orderId,
        string? orderNumber,
        DateTime createdAtUtc) =>
        new()
        {
            Id = id,
            Type = type,
            Title = title,
            Message = message,
            OrderId = orderId,
            OrderNumber = orderNumber,
            CreatedAtUtc = createdAtUtc
        };
}