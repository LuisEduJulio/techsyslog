namespace Techsyslog.Application.Dtos;
public sealed record PagedResultDto<T>(IReadOnlyList<T> Items, int Total);