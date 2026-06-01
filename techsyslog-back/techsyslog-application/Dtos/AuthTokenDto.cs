namespace Techsyslog.Application.Dtos;
public sealed record AuthTokenDto(string AccessToken, DateTime ExpiresAtUtc, UserResponseDto User);