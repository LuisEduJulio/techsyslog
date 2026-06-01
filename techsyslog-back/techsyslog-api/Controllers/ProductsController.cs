using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Products.CreateProduct;
using Techsyslog.Application.Products.GetAllProducts;
using Techsyslog.Application.Products.GetProductById;
using Techsyslog.Application.Products.SearchProducts;
using Techsyslog.Application.Products.UpdateProduct;
using Techsyslog.Application.Requests;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Enums;

namespace Techsyslog.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<ProductResponseDto>>>> GetAll(CancellationToken ct)
        => Ok(await mediator.Send(new GetAllProductsQuery(), ct));

    [HttpGet("search")]
    public async Task<ActionResult<Result<PagedResultDto<ProductResponseDto>>>> Search(
        [FromQuery] string? q, [FromQuery] int skip = 0, [FromQuery] int take = 25, CancellationToken ct = default)
        => Ok(await mediator.Send(new SearchProductsQuery(q, skip, take), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<ProductResponseDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProductByIdQuery(id), ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<ProductResponseDto>>> Create(
        [FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(
            new CreateProductCommand(request.Ean, request.Name, request.Value, request.Stock), ct);

        if (!result.Success || result.Data is null) return BadRequest(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<ProductResponseDto>>> Update(
        Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<ProductStatus>(request.Status, ignoreCase: true, out var status))
            return BadRequest(Result<ProductResponseDto>.Fail("Invalid status. Use 'Active' or 'Inactive'."));

        var result = await mediator.Send(
            new UpdateProductCommand(id, request.Ean, request.Name, request.Value, request.Stock, status), ct);

        return result.Success ? Ok(result) : BadRequest(result);
    }
}
