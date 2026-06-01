using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Products.UpdateProduct;
public sealed class UpdateProductCommandHandler(IProductRepository productRepository, ICacheService cache)
    : IRequestHandler<UpdateProductCommand, Result<ProductResponseDto>>
{
    public async Task<Result<ProductResponseDto>> Handle(
        UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
            return Result<ProductResponseDto>.Fail("Product not found.");

        var existingByEan = await productRepository.GetByEanAsync(request.Ean.Trim(), cancellationToken);
        if (existingByEan is not null && existingByEan.Id != request.Id)
            return Result<ProductResponseDto>.Fail("Another product with this EAN already exists.");

        product.Update(request.Ean, request.Name, request.Value, request.Stock, request.Status);
        await productRepository.UpdateAsync(product, cancellationToken);
        await CacheInvalidation.InvalidateProductsAsync(cache, cancellationToken);

        return Result<ProductResponseDto>.Ok(EntityMapper.ToDto(product), "Product updated successfully.");
    }
}