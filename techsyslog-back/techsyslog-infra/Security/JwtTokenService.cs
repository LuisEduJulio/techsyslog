using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Dtos;

namespace Techsyslog.Infra.Security;
public sealed class JwtTokenService(IOptions<JwtSettings> options) : IJwtTokenService
{
    public AuthTokenDto GenerateToken(Guid userId, string name, string email, DateTime createdAtUtc)
    {
        var settings = options.Value;
        var expires = DateTime.UtcNow.AddHours(settings.ExpirationHours);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Email, email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            claims,
            expires: expires,
            signingCredentials: credentials);

        return new AuthTokenDto(
            new JwtSecurityTokenHandler().WriteToken(token),
            expires,
            new UserResponseDto(userId, name, email, createdAtUtc));
    }
}