using Techsyslog.Domain.Entities;

namespace Techsyslog.Domain.Repositories;
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken);
    Task<bool> ExistsByEanAsync(string ean, CancellationToken cancellationToken);
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);
    Task<(IReadOnlyList<Product> Items, int Total)> SearchAsync(string? search, int skip, int take, CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
    Task UpdateAsync(Product product, CancellationToken cancellationToken);
}