using System.Text.Json;
using StackExchange.Redis;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Caching;
using Microsoft.Extensions.Options;

namespace Techsyslog.Infra.Redis;

public sealed class RedisCacheService : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IDatabase _database;
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    private readonly string _instanceName;

    public RedisCacheService(IConnectionMultiplexer connectionMultiplexer, IOptions<RedisSettings> options)
    {
        _connectionMultiplexer = connectionMultiplexer;
        _database = connectionMultiplexer.GetDatabase();
        _instanceName = options.Value.InstanceName;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(BuildKey(key)).ConfigureAwait(false);
        if (value.IsNullOrEmpty)
            return default;

        return JsonSerializer.Deserialize<T>((string)value!, JsonOptions);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions);
        await _database.StringSetAsync(
            BuildKey(key),
            json,
            expiration ?? CacheKeys.DefaultExpiration).ConfigureAwait(false);
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        _database.KeyDeleteAsync(BuildKey(key));

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        var pattern = $"{_instanceName}{prefix}*";
        var endpoints = _connectionMultiplexer.GetEndPoints();

        foreach (var endpoint in endpoints)
        {
            var server = _connectionMultiplexer.GetServer(endpoint);
            if (!server.IsConnected || server.IsReplica)
                continue;

            var keys = server.Keys(pattern: pattern).ToArray();
            if (keys.Length > 0)
                await _database.KeyDeleteAsync(keys).ConfigureAwait(false);
        }
    }

    private string BuildKey(string key) => $"{_instanceName}{key}";
}
