using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Addresses.GetAddressByCep;
public sealed class GetAddressByCepQueryHandler(ICepLookupService cepLookupService)
    : IRequestHandler<GetAddressByCepQuery, Result<CepAddressResponseDto>>
{
    public async Task<Result<CepAddressResponseDto>> Handle(
        GetAddressByCepQuery request,
        CancellationToken cancellationToken)
    {
        var result = await cepLookupService.LookupAsync(request.ZipCode, cancellationToken);

        if (result is null)
            return Result<CepAddressResponseDto>.Fail("CEP not found.");

        return Result<CepAddressResponseDto>.Ok(new CepAddressResponseDto(
            result.ZipCode,
            result.Street,
            result.Neighborhood,
            result.City,
            result.State));
    }
}