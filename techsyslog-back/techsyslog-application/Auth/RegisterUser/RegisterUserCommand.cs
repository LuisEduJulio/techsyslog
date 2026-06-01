using MediatR;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;

namespace Techsyslog.Application.Auth.RegisterUser;
public sealed record RegisterUserCommand(string Name, string Email, string Password)
    : IRequest<Result<UserResponseDto>>;