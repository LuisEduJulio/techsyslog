using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.GetProductById;
public sealed class GetProductByIdQueryHandler(IProductRepository productRepository, ICacheService cache)
    : IRequestHandler<GetProductByIdQuery, Result<ProductResponseDto>>
{
    public async Task<Result<ProductResponseDto>> Handle(
        GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.ProductById(request.Id);
        var cached = await cache.GetAsync<Result<ProductResponseDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return Result<ProductResponseDto>.Fail("Product not found.");

        var result = Result<ProductResponseDto>.Ok(EntityMapper.ToDto(product));
        await cache.SetAsync(cacheKey, result, cancellationToken: cancellationToken);
        return result;
    }
}
