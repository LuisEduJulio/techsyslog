using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Dtos;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Auth.Login;
public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<LoginCommand, Result<AuthTokenDto>>
{
    public async Task<Result<AuthTokenDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<AuthTokenDto>.Fail("Invalid email or password.");

        var token = jwtTokenService.GenerateToken(user.Id, user.Name, user.Email, user.CreatedAtUtc);
        return Result<AuthTokenDto>.Ok(token, "Login successful.");
    }
}