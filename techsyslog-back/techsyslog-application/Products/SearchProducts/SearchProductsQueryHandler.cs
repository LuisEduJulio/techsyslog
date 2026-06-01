using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.SearchProducts;
public sealed class SearchProductsQueryHandler(IProductRepository productRepository)
    : IRequestHandler<SearchProductsQuery, Result<PagedResultDto<ProductResponseDto>>>
{
    public async Task<Result<PagedResultDto<ProductResponseDto>>> Handle(
        SearchProductsQuery request, CancellationToken cancellationToken)
    {
        var take = Math.Clamp(request.Take, 1, 100);
        var skip = Math.Max(0, request.Skip);

        var (items, total) = await productRepository.SearchAsync(request.Search, skip, take, cancellationToken);
        var dtos = items.Select(EntityMapper.ToDto).ToList();

        return Result<PagedResultDto<ProductResponseDto>>.Ok(new PagedResultDto<ProductResponseDto>(dtos, total));
    }
}