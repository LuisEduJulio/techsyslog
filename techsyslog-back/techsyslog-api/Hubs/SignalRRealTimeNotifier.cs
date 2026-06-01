using Microsoft.AspNetCore.SignalR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Dtos;

namespace Techsyslog.Api.Hubs;
public sealed class SignalRRealTimeNotifier(IHubContext<NotificationsHub> hubContext) : IRealTimeNotifier
{
    public Task NotifyOrderCreatedAsync(OrderResponseDto order,
        NotificationResponseDto notification,
        CancellationToken cancellationToken) =>
        hubContext.Clients.All.SendAsync("OrderCreated", new { order, notification }, cancellationToken);
    public Task NotifyDeliveryRegisteredAsync(OrderResponseDto order,
        NotificationResponseDto notification,
        CancellationToken cancellationToken) =>
        hubContext.Clients.All.SendAsync("DeliveryRegistered", new { order, notification }, cancellationToken);
}