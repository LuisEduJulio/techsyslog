using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Products.GetProductById;
public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductResponseDto>>;