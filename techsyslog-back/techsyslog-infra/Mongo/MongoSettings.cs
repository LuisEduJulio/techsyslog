namespace Techsyslog.Infra.Mongo;
public sealed class MongoSettings
{
    public const string SectionName = "Mongo";
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "mongo-techsyslog";
    public string UsersCollection { get; set; } = "users";
    public string OrdersCollection { get; set; } = "orders";
    public string NotificationsCollection { get; set; } = "notifications";
    public string NotificationReadLogsCollection { get; set; } = "notification_read_logs";
    public string ProductsCollection { get; set; } = "products";
}