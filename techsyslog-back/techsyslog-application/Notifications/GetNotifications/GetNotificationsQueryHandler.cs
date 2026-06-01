using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Notifications.GetNotifications;
public sealed class GetNotificationsQueryHandler(
    INotificationRepository notificationRepository,
    INotificationReadLogRepository readLogRepository)
    : IRequestHandler<GetNotificationsQuery, Result<IReadOnlyList<NotificationResponseDto>>>
{
    public async Task<Result<IReadOnlyList<NotificationResponseDto>>> Handle(
        GetNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        var notifications = await notificationRepository.GetAllAsync(cancellationToken);

        var readIds = (await readLogRepository.GetReadNotificationIdsAsync(request.UserId, cancellationToken))
            .ToHashSet();

        var dtos = notifications
            .OrderByDescending(n => n.CreatedAtUtc)
            .Select(n => EntityMapper.ToDto(n, readIds.Contains(n.Id)))
            .ToList();

        return Result<IReadOnlyList<NotificationResponseDto>>.Ok(dtos);
    }
}