using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.GetAllProducts;
public sealed class GetAllProductsQueryHandler(IProductRepository productRepository)
    : IRequestHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductResponseDto>>>
{
    public async Task<Result<IReadOnlyList<ProductResponseDto>>> Handle(
        GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<ProductResponseDto>>.Ok(products.Select(EntityMapper.ToDto).ToList());
    }
}