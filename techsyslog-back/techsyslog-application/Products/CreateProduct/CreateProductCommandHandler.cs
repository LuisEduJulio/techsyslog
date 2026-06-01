using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.CreateProduct;
public sealed class CreateProductCommandHandler(IProductRepository productRepository, ICacheService cache)
    : IRequestHandler<CreateProductCommand, Result<ProductResponseDto>>
{
    public async Task<Result<ProductResponseDto>> Handle(
        CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (await productRepository.ExistsByEanAsync(request.Ean.Trim(), cancellationToken))
            return Result<ProductResponseDto>.Fail("A product with this EAN already exists.");

        var product = Product.Create(Guid.NewGuid(), request.Ean, request.Name, request.Value, request.Stock);
        await productRepository.AddAsync(product, cancellationToken);
        await CacheInvalidation.InvalidateProductsAsync(cache, cancellationToken);

        return Result<ProductResponseDto>.Ok(EntityMapper.ToDto(product), "Product created successfully.");
    }
}