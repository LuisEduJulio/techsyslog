using MediatR;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Notifications.MarkAsRead;
public sealed record MarkNotificationAsReadCommand(Guid UserId, Guid NotificationId) : IRequest<Result<bool>>;