using Moq;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Addresses.GetAddressByCep;
using Techsyslog.Application.Addresses.ValidateDeliveryAddress;
using Techsyslog.Application.Auth.Login;
using Techsyslog.Application.Notifications.MarkAsRead;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Application.Orders.RegisterDelivery;
using Techsyslog.Application.Orders.RejectOrder;
using Techsyslog.Application.Orders.UpdateOrder;
using Techsyslog.Application.Products.CreateProduct;
using Techsyslog.Application.Products.GetProductById;
using Techsyslog.Application.Products.UpdateProduct;
using Techsyslog.Application.Auth.RegisterUser;
using Techsyslog.Application.Orders.StartAttendance;
using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;
using Techsyslog.Test.Support;

namespace Techsyslog.Test.Application;

public class ApplicationCoverageTests
{
    [Fact(DisplayName = "Criar pedido com estoque insuficiente deve falhar")]
    public async Task CreateOrder_WhenInsufficientStock_ShouldFail()
    {
        // Arrange
        var product = BogusFakers.CreateProduct(stock: 1);
        var command = BogusFakers.CreateOrderCommand(product.Id, quantity: BogusFakers.Quantity(5, 20));
        var orderRepo = new Mock<IOrderRepository>();
        var productRepo = new Mock<IProductRepository>();
        orderRepo.Setup(r => r.ExistsByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        productRepo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var sut = new CreateOrderCommandHandler(
            orderRepo.Object, productRepo.Object,
            new Mock<INotificationRepository>().Object,
            new Mock<IRealTimeNotifier>().Object,
            NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("Insufficient stock");
    }
    [Fact(DisplayName = "Registrar entrega com pedido inexistente deve falhar")]
    public async Task RegisterDelivery_WhenOrderMissing_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.RegisterDeliveryCommand();
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Order?)null);
        var sut = new RegisterDeliveryCommandHandler(
            repo.Object,
            new Mock<INotificationRepository>().Object,
            new Mock<IRealTimeNotifier>().Object,
            NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Registrar entrega de pedido cancelado deve falhar")]
    public async Task RegisterDelivery_WhenOrderCancelled_ShouldFail()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Cancelled);
        var command = BogusFakers.RegisterDeliveryCommand(order.OrderNumber);
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByOrderNumberAsync(order.OrderNumber, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var sut = new RegisterDeliveryCommandHandler(
            repo.Object,
            new Mock<INotificationRepository>().Object,
            new Mock<IRealTimeNotifier>().Object,
            NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Recusar pedido já finalizado deve falhar")]
    public async Task RejectOrder_WhenFinished_ShouldFail()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Finished);
        var repo = new Mock<IOrderRepository>();
        repo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var sut = new RejectOrderCommandHandler(
            repo.Object,
            new Mock<IProductRepository>().Object,
            new Mock<INotificationRepository>().Object,
            new Mock<IRealTimeNotifier>().Object,
            NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(BogusFakers.RejectOrderCommand(order.Id), CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Atualizar pedido com produto inexistente deve falhar")]
    public async Task UpdateOrder_WhenProductMissing_ShouldFail()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();
        var command = BogusFakers.UpdateOrderCommand(order.Id);
        var orderRepo = new Mock<IOrderRepository>();
        var productRepo = new Mock<IProductRepository>();
        orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        productRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Product?)null);
        var sut = new UpdateOrderCommandHandler(orderRepo.Object, productRepo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Atualizar produto existente deve aplicar as alterações")]
    public async Task UpdateProduct_WhenFound_ShouldSucceed()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        var command = BogusFakers.UpdateProductCommand(product);
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        repo.Setup(r => r.GetByEanAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Product?)null);
        var sut = new UpdateProductCommandHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        product.Name.Should().Be(command.Name);
    }
    [Fact(DisplayName = "Buscar endereço por CEP encontrado deve retornar DTO")]
    public async Task GetAddressByCep_WhenFound_ShouldReturnDto()
    {
        // Arrange
        var lookup = BogusFakers.CepLookupResult();
        var query = BogusFakers.GetAddressByCepQuery(lookup.ZipCode);
        var cep = new Mock<ICepLookupService>();
        cep.Setup(c => c.LookupAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(lookup);
        var sut = new GetAddressByCepQueryHandler(cep.Object);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.City.Should().Be(lookup.City);
    }
    [Fact(DisplayName = "Validar endereço de entrega válido deve retornar DTO normalizado")]
    public async Task ValidateDeliveryAddress_WhenValid_ShouldReturnNormalizedDto()
    {
        // Arrange
        var command = BogusFakers.ValidateDeliveryAddressCommand();
        var sut = new ValidateDeliveryAddressCommandHandler();

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.State.Should().Be(command.State.ToUpperInvariant());
    }
    [Fact(DisplayName = "Marcar notificação inexistente como lida deve falhar")]
    public async Task MarkAsRead_WhenNotificationMissing_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.MarkNotificationAsReadCommand();
        var notificationRepo = new Mock<INotificationRepository>();
        notificationRepo.Setup(r => r.GetByIdAsync(command.NotificationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Notification?)null);
        var sut = new MarkNotificationAsReadCommandHandler(
            notificationRepo.Object,
            new Mock<INotificationReadLogRepository>().Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Login com usuário inexistente deve falhar")]
    public async Task Login_WhenUserNotFound_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.LoginCommand();
        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.User?)null);
        var sut = new LoginCommandHandler(
            userRepo.Object,
            new Mock<IPasswordHasher>().Object,
            new Mock<IJwtTokenService>().Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Atualizar pedido com produto inativo deve falhar")]
    public async Task UpdateOrder_WhenProductInactive_ShouldFail()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        product.Update(product.Ean, product.Name, product.Value, product.Stock, ProductStatus.Inactive);
        var order = BogusFakers.CreateOrder();
        var command = BogusFakers.UpdateOrderCommand(order.Id, product.Id);
        var orderRepo = new Mock<IOrderRepository>();
        var productRepo = new Mock<IProductRepository>();
        orderRepo.Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        productRepo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var sut = new UpdateOrderCommandHandler(orderRepo.Object, productRepo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("not active");
    }
    [Fact(DisplayName = "Atualizar produto inexistente deve falhar")]
    public async Task UpdateProduct_WhenNotFound_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.UpdateProductCommand();
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Techsyslog.Domain.Entities.Product?)null);
        var sut = new UpdateProductCommandHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }
    [Fact(DisplayName = "Buscar produto por id existente deve retornar DTO")]
    public async Task GetProductById_WhenFound_ShouldReturnDto()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        var query = BogusFakers.GetProductByIdQuery(product.Id);
        var repo = new Mock<IProductRepository>();
        repo.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var sut = new GetProductByIdQueryHandler(repo.Object, NoOpCacheService.Instance);

        // Act
        var result = await sut.Handle(query, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Id.Should().Be(product.Id);
    }
    [Fact(DisplayName = "Validadores com comandos válidos devem aceitar os dados")]
    public void Validators_WithValidCommands_ShouldPass()
    {
        // Act & Assert
        new CreateOrderCommandValidator().Validate(BogusFakers.CreateOrderCommand()).IsValid.Should().BeTrue();
        new UpdateOrderCommandValidator().Validate(BogusFakers.UpdateOrderCommand()).IsValid.Should().BeTrue();
        new StartAttendanceCommandValidator().Validate(BogusFakers.StartAttendanceCommand()).IsValid.Should().BeTrue();
        new RejectOrderCommandValidator().Validate(BogusFakers.RejectOrderCommand()).IsValid.Should().BeTrue();
        new RegisterDeliveryCommandValidator().Validate(BogusFakers.RegisterDeliveryCommand()).IsValid.Should().BeTrue();
        new GetAddressByCepQueryValidator().Validate(BogusFakers.GetAddressByCepQuery()).IsValid.Should().BeTrue();
        new ValidateDeliveryAddressCommandValidator().Validate(BogusFakers.ValidateDeliveryAddressCommand()).IsValid.Should().BeTrue();
        new MarkNotificationAsReadCommandValidator().Validate(BogusFakers.MarkNotificationAsReadCommand()).IsValid.Should().BeTrue();
        new UpdateProductCommandValidator().Validate(BogusFakers.UpdateProductCommand()).IsValid.Should().BeTrue();
        new RegisterUserCommandValidator().Validate(BogusFakers.RegisterUserCommand()).IsValid.Should().BeTrue();
        new LoginCommandValidator().Validate(BogusFakers.LoginCommand()).IsValid.Should().BeTrue();
    }
}
