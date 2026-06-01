using MediatR;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Notifications.MarkAsRead;
public sealed class MarkNotificationAsReadCommandHandler(
    INotificationRepository notificationRepository,
    INotificationReadLogRepository readLogRepository)
    : IRequestHandler<MarkNotificationAsReadCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await notificationRepository.GetByIdAsync(request.NotificationId, cancellationToken);

        if (notification is null)
            return Result<bool>.Fail("Notification not found.");

        if (await readLogRepository.ExistsAsync(request.UserId, request.NotificationId, cancellationToken))
            return Result<bool>.Ok(true, "Notification already marked as read.");

        var readLog = NotificationReadLog.Create(Guid.NewGuid(), request.UserId, request.NotificationId);
        await readLogRepository.AddAsync(readLog, cancellationToken);

        return Result<bool>.Ok(true, "Notification marked as read.");
    }
}