using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Dashboard.GetDashboardSummary;
public sealed class GetDashboardSummaryQueryHandler(
    IOrderRepository orderRepository,
    INotificationRepository notificationRepository)
    : IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryDto>>
{
    public async Task<Result<DashboardSummaryDto>> Handle(
        GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var orderCounts = await orderRepository.GetCountsAsync(cancellationToken);
        var unreadNotifications = await notificationRepository.CountUnreadForUserAsync(
            request.UserId, cancellationToken);

        return Result<DashboardSummaryDto>.Ok(new DashboardSummaryDto(
            orderCounts.Total,
            orderCounts.Pending,
            orderCounts.Delivered,
            unreadNotifications));
    }
}