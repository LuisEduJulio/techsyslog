using Techsyslog.Domain.Entities;

namespace Techsyslog.Domain.Repositories;
public interface INotificationReadLogRepository
{
    Task<bool> ExistsAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> GetReadNotificationIdsAsync(Guid userId, CancellationToken cancellationToken);
    Task AddAsync(NotificationReadLog readLog, CancellationToken cancellationToken);
}