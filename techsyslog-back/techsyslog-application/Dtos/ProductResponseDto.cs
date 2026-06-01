namespace Techsyslog.Application.Dtos;
public sealed record ProductResponseDto(
    Guid Id,
    string Ean,
    string Name,
    decimal Value,
    int Stock,
    string Status,
    DateTime CreatedAtUtc);