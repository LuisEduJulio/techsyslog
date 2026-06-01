using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Products.GetAllProducts;
public sealed record GetAllProductsQuery : IRequest<Result<IReadOnlyList<ProductResponseDto>>>;