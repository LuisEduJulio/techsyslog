using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.GetAllProducts;
public sealed class GetAllProductsQueryHandler(IProductRepository productRepository, ICacheService cache)
    : IRequestHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductResponseDto>>>
{
    public async Task<Result<IReadOnlyList<ProductResponseDto>>> Handle(
        GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.ProductsAll();
        var cached = await cache.GetAsync<Result<IReadOnlyList<ProductResponseDto>>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var products = await productRepository.GetAllAsync(cancellationToken);
        var result = Result<IReadOnlyList<ProductResponseDto>>.Ok(products.Select(EntityMapper.ToDto).ToList());
        await cache.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }
}
