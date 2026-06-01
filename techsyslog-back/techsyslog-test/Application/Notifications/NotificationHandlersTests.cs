using Moq;
using Techsyslog.Application.Dashboard.GetDashboardSummary;
using Techsyslog.Application.Notifications.GetNotifications;
using Techsyslog.Application.Notifications.MarkAsRead;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Application.Notifications;
public class NotificationHandlersTests
{
    [Fact(DisplayName = "Resumo do dashboard deve agregar contagens de pedidos e notificações")]
    public async Task GetDashboardSummary_ShouldAggregateCounts()
    {
        // Arrange
        var query = BogusFakers.GetDashboardSummaryQuery();
        var counts = BogusFakers.OrderCounts();
        var unread = BogusFakers.Quantity(1, 20);
        var orderRepo = new Mock<IOrderRepository>();
        var notificationRepo = new Mock<INotificationRepository>();
        orderRepo.Setup(r => r.GetCountsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(counts);
        notificationRepo.Setup(r => r.CountUnreadForUserAsync(query.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(unread);
        var sut = new GetDashboardSummaryQueryHandler(orderRepo.Object, notificationRepo.Object);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.TotalOrders.Should().Be(counts.Total);
        result.Data.PendingOrders.Should().Be(counts.Pending);
        result.Data.DeliveredOrders.Should().Be(counts.Delivered);
        result.Data.UnreadNotifications.Should().Be(unread);
    }
    [Fact(DisplayName = "Listar notificações deve indicar status de leitura por usuário")]
    public async Task GetNotifications_ShouldMarkReadStatus()
    {
        // Arrange
        var query = BogusFakers.GetNotificationsQuery();
        var notification = BogusFakers.CreateNotification();
        var notificationRepo = new Mock<INotificationRepository>();
        var readLogRepo = new Mock<INotificationReadLogRepository>();
        notificationRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([notification]);
        readLogRepo.Setup(r => r.GetReadNotificationIdsAsync(query.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([notification.Id]);
        var sut = new GetNotificationsQueryHandler(notificationRepo.Object, readLogRepo.Object);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Single().IsRead.Should().BeTrue();
    }
    [Fact(DisplayName = "Marcar notificação já lida deve retornar sucesso idempotente")]
    public async Task MarkAsRead_WhenAlreadyRead_ShouldReturnOk()
    {
        // Arrange
        var command = BogusFakers.MarkNotificationAsReadCommand();
        var notification = BogusFakers.CreateNotification();
        var notificationRepo = new Mock<INotificationRepository>();
        var readLogRepo = new Mock<INotificationReadLogRepository>();
        notificationRepo.Setup(r => r.GetByIdAsync(command.NotificationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(notification);
        readLogRepo.Setup(r => r.ExistsAsync(command.UserId, command.NotificationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var sut = new MarkNotificationAsReadCommandHandler(notificationRepo.Object, readLogRepo.Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        readLogRepo.Verify(r => r.AddAsync(It.IsAny<Techsyslog.Domain.Entities.NotificationReadLog>(), It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact(DisplayName = "Marcar notificação não lida deve criar log de leitura")]
    public async Task MarkAsRead_WhenUnread_ShouldCreateLog()
    {
        // Arrange
        var command = BogusFakers.MarkNotificationAsReadCommand();
        var notificationRepo = new Mock<INotificationRepository>();
        var readLogRepo = new Mock<INotificationReadLogRepository>();
        notificationRepo.Setup(r => r.GetByIdAsync(command.NotificationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(BogusFakers.CreateNotification());
        readLogRepo.Setup(r => r.ExistsAsync(command.UserId, command.NotificationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var sut = new MarkNotificationAsReadCommandHandler(notificationRepo.Object, readLogRepo.Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        readLogRepo.Verify(r => r.AddAsync(It.IsAny<Techsyslog.Domain.Entities.NotificationReadLog>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}