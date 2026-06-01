namespace Techsyslog.Application.Dtos;
public sealed record UserResponseDto(Guid Id, string Name, string Email, DateTime CreatedAtUtc);