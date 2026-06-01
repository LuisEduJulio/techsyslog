using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Addresses.GetAddressByCep;
public sealed record GetAddressByCepQuery(string ZipCode) : IRequest<Result<CepAddressResponseDto>>;