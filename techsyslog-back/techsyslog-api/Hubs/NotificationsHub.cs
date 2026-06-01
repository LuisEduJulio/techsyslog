using Microsoft.AspNetCore.SignalR;

namespace Techsyslog.Api.Hubs;
public sealed class NotificationsHub : Hub
{
    public const string HubPath = "/hubs/notifications";
}