using Techsyslog.Application.Dtos;

namespace Techsyslog.Application.Abstractions;
public interface IJwtTokenService
{
    AuthTokenDto GenerateToken(Guid userId, string name, string email, DateTime createdAtUtc);
}