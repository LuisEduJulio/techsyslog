using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class OrderTests
{
    [Fact(DisplayName = "Criação de pedido com dados válidos deve definir status pendente e calcular o valor")]
    public void Create_WithValidData_ShouldSetPendingStatusAndCalculateValue()
    {
        // Arrange
        var quantity = BogusFakers.Quantity(2, 10);
        var unitPrice = BogusFakers.UnitPrice();
        var item = BogusFakers.CreateOrderItem(quantity: quantity, unitPrice: unitPrice);
        var address = BogusFakers.CreateAddress();
        var orderNumberRaw = BogusFakers.OrderNumberRaw();
        var descriptionRaw = $"  {BogusFakers.Description()}  ";

        // Act
        var customerName = BogusFakers.PersonName();
        var whatsApp = Techsyslog.Domain.ValueObjects.WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneDigits());

        var order = Techsyslog.Domain.Entities.Order.Create(
            BogusFakers.NewGuid(),
            orderNumberRaw,
            customerName,
            whatsApp,
            descriptionRaw,
            address,
            [item],
            BogusFakers.NewGuid());

        // Assert
        order.Status.Should().Be(OrderStatus.Pending);
        order.OrderNumber.Should().Be(orderNumberRaw.Trim().ToUpperInvariant());
        order.CustomerName.Should().Be(customerName);
        order.WhatsAppPhone.Should().Be(whatsApp.Value);
        order.Description.Should().Be(descriptionRaw.Trim());
        order.Value.Should().Be(decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero));
        order.Items.Should().HaveCount(1);
    }

    [Fact(DisplayName = "Criação de pedido sem nome do cliente deve lançar exceção de domínio")]
    public void Create_WithoutCustomerName_ShouldThrow()
    {
        var item = BogusFakers.CreateOrderItem();
        var act = () => Techsyslog.Domain.Entities.Order.Create(
            BogusFakers.NewGuid(),
            BogusFakers.OrderNumber(),
            BogusFakers.EmptyPersonName(),
            Techsyslog.Domain.ValueObjects.WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneDigits()),
            BogusFakers.Description(),
            BogusFakers.CreateAddress(),
            [item],
            BogusFakers.NewGuid());

        act.Should().Throw<DomainException>().WithMessage("Customer name is required.");
    }

    [Fact(DisplayName = "Criação de pedido com número inválido deve lançar exceção de domínio")]
    public void Create_WithInvalidOrderNumber_ShouldThrow()
    {
        // Arrange
        var item = BogusFakers.CreateOrderItem();
        var orderNumber = BogusFakers.InvalidOrderNumber();

        // Act
        var act = () => Techsyslog.Domain.Entities.Order.Create(
            BogusFakers.NewGuid(),
            orderNumber,
            BogusFakers.PersonName(),
            Techsyslog.Domain.ValueObjects.WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneDigits()),
            BogusFakers.Description(),
            BogusFakers.CreateAddress(),
            [item],
            BogusFakers.NewGuid());

        // Assert
        act.Should().Throw<DomainException>().WithMessage("Order number is required.");
    }

    [Fact(DisplayName = "Iniciar atendimento de pedido pendente deve alterar o status para em atendimento")]
    public void StartAttendance_FromPending_ShouldChangeStatus()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();

        // Act
        order.StartAttendance();

        // Assert
        order.Status.Should().Be(OrderStatus.InAttendance);
    }

    [Fact(DisplayName = "Iniciar atendimento de pedido que não está pendente deve lançar exceção")]
    public void StartAttendance_WhenNotPending_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.InAttendance);

        // Act
        var act = () => order.StartAttendance();

        // Assert
        act.Should().Throw<DomainException>();
    }

    [Fact(DisplayName = "Finalizar pedido com data válida deve definir status como finalizado")]
    public void Finish_WithValidDate_ShouldSetFinished()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.InAttendance);
        var finishedAt = BogusFakers.UtcNow();

        // Act
        order.Finish(finishedAt);

        // Assert
        order.Status.Should().Be(OrderStatus.Finished);
        order.FinishedAtUtc.Should().Be(finishedAt);
    }

    [Fact(DisplayName = "Finalizar pedido com data futura deve lançar exceção")]
    public void Finish_WithFutureDate_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.InAttendance);

        // Act
        var act = () => order.Finish(BogusFakers.FutureUtc());

        // Assert
        act.Should().Throw<DomainException>().WithMessage("Finish date cannot be in the future.");
    }

    [Fact(DisplayName = "Cancelar pedido pendente deve definir status como cancelado")]
    public void Cancel_FromPending_ShouldSetCancelled()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();

        // Act
        order.Cancel();

        // Assert
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact(DisplayName = "Cancelar pedido já finalizado deve lançar exceção")]
    public void Cancel_WhenFinished_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Finished);

        // Act
        var act = () => order.Cancel();

        // Assert
        act.Should().Throw<DomainException>().WithMessage("Finished orders cannot be cancelled.");
    }

    [Fact(DisplayName = "Atualizar pedido com novos itens deve recalcular o valor total")]
    public void Update_WithNewItems_ShouldRecalculateValue()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.InAttendance);
        var quantity = BogusFakers.Quantity(2, 10);
        var unitPrice = BogusFakers.UnitPrice(1, 50);
        var newItems = new[] { BogusFakers.CreateOrderItem(quantity: quantity, unitPrice: unitPrice) };
        var newDescription = BogusFakers.Description();

        // Act
        order.Update(
            BogusFakers.PersonName(),
            Techsyslog.Domain.ValueObjects.WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneDigits()),
            newDescription,
            BogusFakers.CreateAddress(),
            newItems);

        // Assert
        order.Description.Should().Be(newDescription);
        order.Value.Should().Be(decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero));
    }
}
