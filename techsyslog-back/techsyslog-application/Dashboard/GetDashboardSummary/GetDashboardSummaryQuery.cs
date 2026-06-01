using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Dashboard.GetDashboardSummary;
public sealed record GetDashboardSummaryQuery(Guid UserId) : IRequest<Result<DashboardSummaryDto>>;