using Techsyslog.Application.Dtos;

namespace Techsyslog.Application.Abstractions;
public interface IRealTimeNotifier
{
    Task NotifyOrderCreatedAsync(OrderResponseDto order, NotificationResponseDto notification, CancellationToken cancellationToken);
    Task NotifyDeliveryRegisteredAsync(OrderResponseDto order, NotificationResponseDto notification, CancellationToken cancellationToken);
}