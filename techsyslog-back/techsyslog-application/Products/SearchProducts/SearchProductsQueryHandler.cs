using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.SearchProducts;
public sealed class SearchProductsQueryHandler(IProductRepository productRepository, ICacheService cache)
    : IRequestHandler<SearchProductsQuery, Result<PagedResultDto<ProductResponseDto>>>
{
    public async Task<Result<PagedResultDto<ProductResponseDto>>> Handle(
        SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(request.Take, 1, 100);
        var skip = Math.Max(0, request.Skip);
        var cacheKey = CacheKeys.ProductsSearch(request.Search, skip, take);

        var cached = await cache.GetAsync<Result<PagedResultDto<ProductResponseDto>>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var (items, total) = await productRepository.SearchAsync(request.Search, skip, take, cancellationToken);
        var dtos = items.Select(EntityMapper.ToDto).ToList();
        var result = Result<PagedResultDto<ProductResponseDto>>.Ok(new PagedResultDto<ProductResponseDto>(dtos, total));
        await cache.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }
}
