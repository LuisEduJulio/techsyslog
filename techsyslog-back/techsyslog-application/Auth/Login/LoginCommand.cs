using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Auth.Login;
public sealed record LoginCommand(string Email, string Password) : IRequest<Result<AuthTokenDto>>;