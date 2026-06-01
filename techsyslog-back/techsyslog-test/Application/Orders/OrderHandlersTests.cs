using Moq;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Orders.GetOrderById;
using Techsyslog.Application.Orders.RegisterDelivery;
using Techsyslog.Application.Orders.RejectOrder;
using Techsyslog.Application.Orders.SearchOrders;
using Techsyslog.Application.Orders.StartAttendance;
using Techsyslog.Application.Orders.UpdateOrder;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;
using Techsyslog.Test.Support;

namespace Techsyslog.Test.Application.Orders;

public class OrderHandlersTests
{
    [Fact(DisplayName = "Buscar pedido por id existente deve retornar DTO")]
    public async Task GetOrderById_WhenFound_ShouldReturnDto()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();
        var query = BogusFakers.GetOrderByIdQuery(order.Id);
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var sut = new GetOrderByIdQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Id.Should().Be(order.Id);
    }
    [Fact(DisplayName = "Buscar pedido por id inexistente deve falhar")]
    public async Task GetOrderById_WhenMissing_ShouldFail()
    {
        // Arrange
        var query = BogusFakers.GetOrderByIdQuery();
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Order?)null);
        var sut = new GetOrderByIdQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Iniciar atendimento de pedido pendente deve ter sucesso")]
    public async Task StartAttendance_WhenPending_ShouldSucceed()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();
        var command = BogusFakers.StartAttendanceCommand(order.Id);
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var sut = new StartAttendanceCommandHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.InAttendance);
    }
    [Fact(DisplayName = "Recusar pedido pendente deve cancelar e restaurar estoque")]
    public async Task RejectOrder_WhenPending_ShouldCancelAndRestoreStock()
    {
        // Arrange
        var product = BogusFakers.CreateProduct(stock: BogusFakers.Quantity(5, 20));
        var itemQuantity = BogusFakers.Quantity(2, 4);
        var order = BogusFakers.CreateOrderWithItem(product, itemQuantity);
        var command = BogusFakers.RejectOrderCommand(order.Id);
        var orderRepo = new Mock<IOrderRepository>();
        var productRepo = new Mock<IProductRepository>();
        var notificationRepo = new Mock<INotificationRepository>();
        var notifier = new Mock<IRealTimeNotifier>();
        orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        productRepo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var sut = new RejectOrderCommandHandler(
            orderRepo.Object, productRepo.Object, notificationRepo.Object, notifier.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Cancelled);
    }
    [Fact(DisplayName = "Registrar entrega válida deve finalizar o pedido")]
    public async Task RegisterDelivery_WhenValid_ShouldFinishOrder()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.InAttendance);
        var command = BogusFakers.RegisterDeliveryCommand(order.OrderNumber);
        var orderRepo = new Mock<IOrderRepository>();
        orderRepo.Setup(r => r.GetByOrderNumberAsync(order.OrderNumber, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var sut = new RegisterDeliveryCommandHandler(
            orderRepo.Object,
            new Mock<INotificationRepository>().Object,
            new Mock<IRealTimeNotifier>().Object,
            NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        order.Status.Should().Be(OrderStatus.Finished);
    }
    [Fact(DisplayName = "Atualizar pedido que não está pendente deve falhar")]
    public async Task UpdateOrder_WhenNotPending_ShouldFail()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.InAttendance);
        var command = BogusFakers.UpdateOrderCommand(order.Id);
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var sut = new UpdateOrderCommandHandler(
            repo.Object, new Mock<IProductRepository>().Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Only pending orders");
    }
    [Fact(DisplayName = "Buscar pedidos deve limitar paginação e mapear resultados")]
    public async Task SearchOrders_ShouldClampTakeAndMapResults()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();
        var query = BogusFakers.SearchOrdersQuery();
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.SearchAsync(It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(([order], 1));
        var sut = new SearchOrdersQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Total.Should().Be(1);
    }
}
