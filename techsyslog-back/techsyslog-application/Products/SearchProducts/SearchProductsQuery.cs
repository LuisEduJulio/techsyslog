using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Products.SearchProducts;
public sealed record SearchProductsQuery(string? Search, int Skip, int Take)
    : IRequest<Result<PagedResultDto<ProductResponseDto>>>;