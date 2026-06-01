namespace Techsyslog.Application.Caching;

public static class CacheKeys
{
    public const string ProductsPrefix = "products:";
    public const string OrdersPrefix = "orders:";

    public static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(5);

    public static string ProductsAll() => $"{ProductsPrefix}all";

    public static string ProductById(Guid id) => $"{ProductsPrefix}id:{id}";

    public static string ProductsSearch(string? search, int skip, int take) =>
        $"{ProductsPrefix}search:{search ?? string.Empty}:{skip}:{take}";

    public static string OrdersAll() => $"{OrdersPrefix}all";

    public static string OrderById(Guid id) => $"{OrdersPrefix}id:{id}";

    public static string OrdersSearch(string? search, int skip, int take) =>
        $"{OrdersPrefix}search:{search ?? string.Empty}:{skip}:{take}";
}
