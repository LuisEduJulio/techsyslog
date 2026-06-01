using Techsyslog.Application.Abstractions;

namespace Techsyslog.Application.Caching;

public static class CacheInvalidation
{
    public static Task InvalidateProductsAsync(ICacheService cache, CancellationToken cancellationToken = default) =>
        cache.RemoveByPrefixAsync(CacheKeys.ProductsPrefix, cancellationToken);

    public static Task InvalidateOrdersAsync(ICacheService cache, CancellationToken cancellationToken = default) =>
        cache.RemoveByPrefixAsync(CacheKeys.OrdersPrefix, cancellationToken);

    public static async Task InvalidateProductsAndOrdersAsync(
        ICacheService cache,
        CancellationToken cancellationToken = default)
    {
        await InvalidateProductsAsync(cache, cancellationToken).ConfigureAwait(false);
        await InvalidateOrdersAsync(cache, cancellationToken).ConfigureAwait(false);
    }
}
