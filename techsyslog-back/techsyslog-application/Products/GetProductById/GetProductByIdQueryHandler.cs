using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.GetProductById;
public sealed class GetProductByIdQueryHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductByIdQuery, Result<ProductResponseDto>>
{
    public async Task<Result<ProductResponseDto>> Handle(
        GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return Result<ProductResponseDto>.Fail("Product not found.");

        return Result<ProductResponseDto>.Ok(EntityMapper.ToDto(product));
    }
}