using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Addresses.ValidateDeliveryAddress;

public sealed record ValidateDeliveryAddressCommand(
    string ZipCode,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string State) : IRequest<Result<DeliveryAddressDto>>;
