namespace Techsyslog.Application.Dtos;
public sealed record OrderSelectItemDto(
    Guid Id,
    string OrderNumber,
    DateTime CreatedAtUtc);