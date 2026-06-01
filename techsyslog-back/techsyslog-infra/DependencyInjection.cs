using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using StackExchange.Redis;
using Techsyslog.Application.Abstractions;
using Techsyslog.Domain.Repositories;
using Techsyslog.Infra.ExternalApis;
using Techsyslog.Infra.Mongo.Repositories;
using Techsyslog.Infra.Redis;
using Techsyslog.Infra.Security;

namespace Techsyslog.Infra;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.Configure<Mongo.MongoSettings>(configuration.GetSection(Mongo.MongoSettings.SectionName));
        services.Configure<RedisSettings>(configuration.GetSection(RedisSettings.SectionName));

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var settings = configuration.GetSection(RedisSettings.SectionName).Get<RedisSettings>()
                ?? new RedisSettings();
            return ConnectionMultiplexer.Connect(settings.ConnectionString);
        });

        services.AddSingleton<ICacheService, RedisCacheService>();

        services.AddSingleton(sp =>
        {
            var settings = configuration.GetSection(Mongo.MongoSettings.SectionName).Get<Mongo.MongoSettings>()
                ?? new Mongo.MongoSettings();
            return new MongoClient(settings.ConnectionString).GetDatabase(settings.DatabaseName);
        });

        services.AddHostedService<Mongo.MongoInitializerHostedService>();

        services.AddScoped<IUserRepository, UserMongoRepository>();
        services.AddScoped<IOrderRepository, OrderMongoRepository>();
        services.AddScoped<INotificationRepository, NotificationMongoRepository>();
        services.AddScoped<INotificationReadLogRepository, NotificationReadLogMongoRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IProductRepository, ProductMongoRepository>();

        services.AddHttpClient<ICepLookupService, ViaCepLookupService>(client =>
        {
            client.BaseAddress = new Uri("https://viacep.com.br/ws/");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}