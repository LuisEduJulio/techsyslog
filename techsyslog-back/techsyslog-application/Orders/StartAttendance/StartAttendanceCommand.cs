using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Orders.StartAttendance;
public sealed record StartAttendanceCommand(Guid OrderId) : IRequest<Result<OrderResponseDto>>;