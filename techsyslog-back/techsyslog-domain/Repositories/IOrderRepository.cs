using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Orders;

namespace Techsyslog.Domain.Repositories;
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken);
    Task<bool> ExistsByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken);
    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrderCounts> GetCountsAsync(CancellationToken cancellationToken);
    Task<(IReadOnlyList<Order> Items, int Total)> SearchAsync(string? search, int skip, int take, CancellationToken cancellationToken);
    Task<(IReadOnlyList<OrderDeliverySelectItem> Items, int Total)> ListForDeliverySelectAsync(
        string? search, int skip, int take, CancellationToken cancellationToken);
    Task AddAsync(Order order, CancellationToken cancellationToken);
    Task UpdateAsync(Order order, CancellationToken cancellationToken);
}