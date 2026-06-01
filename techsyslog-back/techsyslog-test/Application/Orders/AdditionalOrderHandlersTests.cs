using Moq;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Application.Orders.GetAllOrders;
using Techsyslog.Application.Orders.ListOrdersForDeliverySelect;
using Techsyslog.Application.Orders.UpdateOrder;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;
using Techsyslog.Test.Support;

namespace Techsyslog.Test.Application.Orders;
public class AdditionalOrderHandlersTests
{
    [Fact(DisplayName = "Listar todos os pedidos deve retornar lista mapeada")]
    public async Task GetAllOrders_ShouldReturnAllMapped()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([order]);
        var sut = new GetAllOrdersQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(new GetAllOrdersQuery(), CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(1);
    }
    [Fact(DisplayName = "Listar pedidos para seleção de entrega deve mapear itens")]
    public async Task ListOrdersForDeliverySelect_ShouldMapSelectItems()
    {
        // Arrange
        var selectItem = BogusFakers.OrderDeliverySelectItem();
        var query = BogusFakers.ListOrdersForDeliverySelectQuery();
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.ListForDeliverySelectAsync(
                It.IsAny<string?>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(([selectItem], 1));
        var sut = new ListOrdersForDeliverySelectQueryHandler(repo.Object);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Items[0].OrderNumber.Should().Be(selectItem.OrderNumber);
    }
    [Fact(DisplayName = "Atualizar pedido pendente com estoque válido deve ter sucesso")]
    public async Task UpdateOrder_WhenPendingAndValidStock_ShouldSucceed()
    {
        // Arrange
        var product = BogusFakers.CreateProduct(stock: BogusFakers.Quantity(10, 50));
        var order = BogusFakers.CreateOrderWithItem(product, BogusFakers.Quantity(1, 3));
        var newDescription = BogusFakers.Description();
        var newQuantity = BogusFakers.Quantity(2, 5);
        var command = new UpdateOrderCommand(
            order.Id,
            BogusFakers.PersonName(),
            BogusFakers.WhatsAppPhoneDigits(),
            newDescription,
            BogusFakers.DeliveryAddressDto(),
            [new OrderItemCommand(product.Id, newQuantity)]);
        var orderRepo = new Mock<IOrderRepository>();
        var productRepo = new Mock<IProductRepository>();
        orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        productRepo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var sut = new UpdateOrderCommandHandler(orderRepo.Object, productRepo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Description.Should().Be(newDescription);
    }
}