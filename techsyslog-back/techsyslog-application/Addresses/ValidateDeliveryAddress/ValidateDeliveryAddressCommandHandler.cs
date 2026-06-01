using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.ValueObjects;

namespace Techsyslog.Application.Addresses.ValidateDeliveryAddress;

public sealed class ValidateDeliveryAddressCommandHandler
    : IRequestHandler<ValidateDeliveryAddressCommand, Result<DeliveryAddressDto>>
{
    public Task<Result<DeliveryAddressDto>> Handle(
        ValidateDeliveryAddressCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var address = DeliveryAddress.Create(
                request.ZipCode,
                request.Street,
                request.Number,
                request.Neighborhood,
                request.City,
                request.State);

            return Task.FromResult(Result<DeliveryAddressDto>.Ok(new DeliveryAddressDto(
                address.ZipCode,
                address.Street,
                address.Number,
                address.Neighborhood,
                address.City,
                address.State)));
        }
        catch (DomainException ex)
        {
            return Task.FromResult(Result<DeliveryAddressDto>.Fail(ex.Message));
        }
    }
}
