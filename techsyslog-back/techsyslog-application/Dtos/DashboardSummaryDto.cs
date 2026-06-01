namespace Techsyslog.Application.Dtos;
public sealed record DashboardSummaryDto(
    int TotalOrders,
    int PendingOrders,
    int DeliveredOrders,
    int UnreadNotifications);