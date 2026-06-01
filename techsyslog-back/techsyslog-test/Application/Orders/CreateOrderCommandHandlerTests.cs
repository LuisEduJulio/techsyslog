using Moq;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Dtos;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;
using Techsyslog.Test.Support;

namespace Techsyslog.Test.Application.Orders;
public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<INotificationRepository> _notificationRepository = new();
    private readonly Mock<IRealTimeNotifier> _notifier = new();
    private CreateOrderCommandHandler CreateSut() =>
        new(
            _orderRepository.Object,
            _productRepository.Object,
            _notificationRepository.Object,
            _notifier.Object,
            NoOpCacheService.Instance);
    [Fact(DisplayName = "Criar pedido com produto válido deve persistir pedido, atualizar estoque e notificar")]
    public async Task Handle_WithValidProduct_ShouldCreateOrderAndNotify()
    {
        // Arrange
        var product = BogusFakers.CreateProduct(stock: 10);
        var command = BogusFakers.CreateOrderCommand(product.Id, quantity: 2);
        _orderRepository.Setup(r => r.ExistsByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
        product.Stock.Should().Be(8);
        _orderRepository.Verify(r => r.AddAsync(It.IsAny<Techsyslog.Domain.Entities.Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _notifier.Verify(
            n => n.NotifyOrderCreatedAsync(
                It.IsAny<OrderResponseDto>(),
                It.IsAny<NotificationResponseDto>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    [Fact(DisplayName = "Criar pedido com produto inexistente deve falhar")]
    public async Task Handle_WhenProductNotFound_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.CreateOrderCommand();
        _orderRepository.Setup(r => r.ExistsByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _productRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Product?)null);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("not found");
    }
    [Fact(DisplayName = "Criar pedido com produto inativo deve falhar")]
    public async Task Handle_WhenProductInactive_ShouldFail()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        product.Update(product.Ean, product.Name, product.Value, product.Stock, ProductStatus.Inactive);
        var command = BogusFakers.CreateOrderCommand(product.Id);
        _orderRepository.Setup(r => r.ExistsByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _productRepository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var sut = CreateSut();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("not active");
    }
}
