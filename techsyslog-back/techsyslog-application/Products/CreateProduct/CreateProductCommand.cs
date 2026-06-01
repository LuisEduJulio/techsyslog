using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Products.CreateProduct;
public sealed record CreateProductCommand(
    string Ean,
    string Name,
    decimal Value,
    int Stock) : IRequest<Result<ProductResponseDto>>;