using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Techsyslog.Infra.Mongo.Documents;

namespace Techsyslog.Infra.Mongo;
public sealed class MongoInitializerHostedService(
    IMongoDatabase database,
    IOptions<MongoSettings> settings) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var users = database.GetCollection<UserDocument>(settings.Value.UsersCollection);
        var orders = database.GetCollection<OrderDocument>(settings.Value.OrdersCollection);
        var products = database.GetCollection<ProductDocument>(settings.Value.ProductsCollection);
        var readLogs = database.GetCollection<NotificationReadLogDocument>(settings.Value.NotificationReadLogsCollection);

        var userIndexes = await (await users.Indexes.ListAsync(cancellationToken)).ToListAsync(cancellationToken);
        if (!userIndexes.Any(i => i["name"].AsString == "email_unique"))
        {
            await users.Indexes.CreateOneAsync(
                new CreateIndexModel<UserDocument>(
                    Builders<UserDocument>.IndexKeys.Ascending(x => x.Email),
                    new CreateIndexOptions { Unique = true, Name = "email_unique" }),
                cancellationToken: cancellationToken);
        }

        var orderIndexes = await (await orders.Indexes.ListAsync(cancellationToken)).ToListAsync(cancellationToken);
        if (!orderIndexes.Any(i => i["name"].AsString == "order_number_unique"))
        {
            await orders.Indexes.CreateOneAsync(
                new CreateIndexModel<OrderDocument>(
                    Builders<OrderDocument>.IndexKeys.Ascending(x => x.OrderNumber),
                    new CreateIndexOptions { Unique = true, Name = "order_number_unique" }),
                cancellationToken: cancellationToken);
        }

        var productIndexes = await (await products.Indexes.ListAsync(cancellationToken)).ToListAsync(cancellationToken);
        if (!productIndexes.Any(i => i["name"].AsString == "ean_unique"))
        {
            await products.Indexes.CreateOneAsync(
                new CreateIndexModel<ProductDocument>(
                    Builders<ProductDocument>.IndexKeys.Ascending(x => x.Ean),
                    new CreateIndexOptions { Unique = true, Name = "ean_unique" }),
                cancellationToken: cancellationToken);
        }

        var readLogIndexes = await (await readLogs.Indexes.ListAsync(cancellationToken)).ToListAsync(cancellationToken);
        if (!readLogIndexes.Any(i => i["name"].AsString == "user_notification_unique"))
        {
            await readLogs.Indexes.CreateOneAsync(
                new CreateIndexModel<NotificationReadLogDocument>(
                    Builders<NotificationReadLogDocument>.IndexKeys
                        .Ascending(x => x.UserId)
                        .Ascending(x => x.NotificationId),
                    new CreateIndexOptions { Unique = true, Name = "user_notification_unique" }),
                cancellationToken: cancellationToken);
        }
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}