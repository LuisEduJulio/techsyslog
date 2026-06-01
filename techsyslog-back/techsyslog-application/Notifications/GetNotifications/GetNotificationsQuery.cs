using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Notifications.GetNotifications;
public sealed record GetNotificationsQuery(Guid UserId) : IRequest<Result<IReadOnlyList<NotificationResponseDto>>>;