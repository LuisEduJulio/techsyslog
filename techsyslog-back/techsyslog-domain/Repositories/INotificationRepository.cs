using Techsyslog.Domain.Entities;

namespace Techsyslog.Domain.Repositories;
public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> GetAllAsync(CancellationToken cancellationToken);
    Task<int> CountUnreadForUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Notification notification, CancellationToken cancellationToken);
}