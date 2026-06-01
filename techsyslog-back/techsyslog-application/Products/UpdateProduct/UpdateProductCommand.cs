using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Enums;

namespace Techsyslog.Application.Products.UpdateProduct;
public sealed record UpdateProductCommand(
    Guid Id,
    string Ean,
    string Name,
    decimal Value,
    int Stock,
    ProductStatus Status) : IRequest<Result<ProductResponseDto>>;