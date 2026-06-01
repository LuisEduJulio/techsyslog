namespace Techsyslog.Infra.Redis;

public sealed class RedisSettings
{
    public const string SectionName = "Redis";

    public string ConnectionString { get; set; } = "localhost:6379";

    public string InstanceName { get; set; } = "redis-techsyslog:";
}
