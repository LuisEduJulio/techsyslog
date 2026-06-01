namespace Techsyslog.Application.Dtos;
public sealed record NotificationResponseDto(
    Guid Id,
    string Type,
    string Title,
    string Message,
    Guid? OrderId,
    string? OrderNumber,
    DateTime CreatedAtUtc,
    bool IsRead);