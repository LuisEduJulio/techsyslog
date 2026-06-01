namespace Techsyslog.Domain.Entities;
public sealed class NotificationReadLog
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid NotificationId { get; private set; }
    public DateTime ReadAtUtc { get; private set; }
    private NotificationReadLog() { }
    public static NotificationReadLog Create(Guid id, Guid userId, Guid notificationId) =>
        new()
        {
            Id = id,
            UserId = userId,
            NotificationId = notificationId,
            ReadAtUtc = DateTime.UtcNow
        };
    public static NotificationReadLog FromPersistence(
        Guid id,
        Guid userId,
        Guid notificationId,
        DateTime readAtUtc) =>
        new()
        {
            Id = id,
            UserId = userId,
            NotificationId = notificationId,
            ReadAtUtc = readAtUtc
        };
}