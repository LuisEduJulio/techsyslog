using MediatR;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Mappings;
using Techsyslog.Domain.Common;
using Techsyslog.Domain.Entities;
using Techsyslog.Domain.Repositories;

namespace Techsyslog.Application.Auth.RegisterUser;
public sealed class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<RegisterUserCommand, Result<UserResponseDto>>
{
    public async Task<Result<UserResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(email, cancellationToken))
            return Result<UserResponseDto>.Fail("Email is already registered.");

        var user = User.Create(
            Guid.NewGuid(),
            request.Name,
            email,
            passwordHasher.Hash(request.Password));

        await userRepository.AddAsync(user, cancellationToken);

        return Result<UserResponseDto>.Ok(EntityMapper.ToDto(user), "User registered successfully.");
    }
}