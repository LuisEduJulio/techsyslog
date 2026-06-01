using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Orders.GetAllOrders;
public sealed class GetAllOrdersQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<GetAllOrdersQuery, Result<IReadOnlyList<OrderResponseDto>>>
{
    public async Task<Result<IReadOnlyList<OrderResponseDto>>> Handle(
        GetAllOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
       
        var dtos = orders.Select(EntityMapper.ToDto).ToList();
        
        return Result<IReadOnlyList<OrderResponseDto>>.Ok(dtos);
    }
}