using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Domain.Orders;
using Techsyslog.Domain.ValueObjects;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class PersistenceAndEdgeCaseTests
{
    [Fact(DisplayName = "Reidratar pedido a partir da persistência deve restaurar o estado")]
    public void Order_FromPersistence_ShouldRehydrateState()
    {
        // Arrange
        var address = BogusFakers.CreateAddress();
        var item = BogusFakers.CreateOrderItem();
        var id = BogusFakers.NewGuid();
        var value = BogusFakers.ProductValue();
        var finishedAt = BogusFakers.PastUtc();

        // Act
        var order = Techsyslog.Domain.Entities.Order.FromPersistence(
            id,
            BogusFakers.OrderNumber(),
            BogusFakers.PersonName(),
            BogusFakers.WhatsAppPhoneDigits(),
            BogusFakers.Description(),
            value,
            address,
            [item],
            OrderStatus.Finished,
            finishedAt,
            BogusFakers.NewGuid(),
            BogusFakers.PastUtc(60),
            BogusFakers.UtcNow());

        // Assert
        order.Id.Should().Be(id);
        order.Status.Should().Be(OrderStatus.Finished);
        order.Value.Should().Be(value);
    }
    [Fact(DisplayName = "Reidratar produto a partir da persistência deve restaurar os dados")]
    public void Product_FromPersistence_ShouldRehydrate()
    {
        // Act
        var product = Techsyslog.Domain.Entities.Product.FromPersistence(
            BogusFakers.NewGuid(),
            BogusFakers.Ean(),
            BogusFakers.ProductName(),
            BogusFakers.ProductValue(),
            BogusFakers.Stock(),
            ProductStatus.Inactive,
            BogusFakers.PastUtc());

        // Assert
        product.Status.Should().Be(ProductStatus.Inactive);
    }
    [Fact(DisplayName = "Reidratar usuário a partir da persistência deve restaurar o e-mail")]
    public void User_FromPersistence_ShouldRehydrate()
    {
        // Arrange
        var email = BogusFakers.Email();

        // Act
        var user = Techsyslog.Domain.Entities.User.FromPersistence(
            BogusFakers.NewGuid(),
            BogusFakers.PersonName(),
            email,
            BogusFakers.PasswordHashPlaceholder(),
            BogusFakers.PastUtc());

        // Assert
        user.Email.Should().Be(email);
    }
    [Fact(DisplayName = "Reidratar item de pedido a partir da persistência deve calcular o total")]
    public void OrderItem_FromPersistence_ShouldRehydrate()
    {
        // Arrange
        var quantity = BogusFakers.Quantity(2, 10);
        var unitPrice = BogusFakers.UnitPrice();

        // Act
        var item = OrderItem.FromPersistence(
            BogusFakers.NewGuid(),
            BogusFakers.ProductName(),
            BogusFakers.Ean(),
            quantity,
            unitPrice);

        // Assert
        item.TotalPrice.Should().Be(quantity * unitPrice);
    }
    [Fact(DisplayName = "Reidratar notificação a partir da persistência deve restaurar o tipo")]
    public void Notification_FromPersistence_ShouldRehydrate()
    {
        // Act
        var n = Techsyslog.Domain.Entities.Notification.FromPersistence(
            BogusFakers.NewGuid(),
            NotificationType.DeliveryRegistered,
            BogusFakers.Description(),
            BogusFakers.Description(),
            BogusFakers.NewGuid(),
            BogusFakers.OrderNumber(),
            BogusFakers.PastUtc());

        // Assert
        n.Type.Should().Be(NotificationType.DeliveryRegistered);
    }
    [Fact(DisplayName = "Reidratar log de leitura deve preservar a data de leitura")]
    public void NotificationReadLog_FromPersistence_ShouldRehydrate()
    {
        // Arrange
        var readAt = BogusFakers.PastUtc();

        // Act
        var log = Techsyslog.Domain.Entities.NotificationReadLog.FromPersistence(
            BogusFakers.NewGuid(),
            BogusFakers.NewGuid(),
            BogusFakers.NewGuid(),
            readAt);

        // Assert
        log.ReadAtUtc.Should().Be(readAt);
    }
    [Fact(DisplayName = "Registro de contagem de pedidos deve armazenar total, pendentes e entregues")]
    public void OrderCounts_Record_ShouldHoldValues()
    {
        // Arrange
        var counts = BogusFakers.OrderCounts();

        // Assert
        counts.Total.Should().BePositive();
        counts.Pending.Should().BeGreaterThanOrEqualTo(0);
        counts.Delivered.Should().BeGreaterThanOrEqualTo(0);
    }
    [Fact(DisplayName = "Atualizar pedido já finalizado deve lançar exceção")]
    public void Order_Update_WhenFinished_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Finished);

        // Act
        var act = () => order.Update(
            BogusFakers.PersonName(),
            WhatsAppPhone.Create(BogusFakers.WhatsAppPhoneDigits()),
            BogusFakers.Description(),
            BogusFakers.CreateAddress(),
            [BogusFakers.CreateOrderItem()]);

        // Assert
        act.Should().Throw<DomainException>();
    }
    [Fact(DisplayName = "CEP curto deve retornar formatação sem máscara")]
    public void DeliveryAddress_FormattedZipCode_WithShortZip_ShouldReturnAsIs()
    {
        // Arrange
        var shortZip = BogusFakers.ShortZipCodeDigits();

        // Act
        var address = DeliveryAddress.Create(
            shortZip,
            BogusFakers.StreetName(),
            BogusFakers.StreetNumber(),
            BogusFakers.Neighborhood(),
            BogusFakers.City(),
            BogusFakers.StateAbbr());

        // Assert
        address.FormattedZipCode.Should().Be(shortZip);
    }
    [Fact(DisplayName = "Finalizar pedido cancelado deve lançar exceção")]
    public void Order_Finish_WhenCancelled_ShouldThrow()
    {
        // Arrange
        var order = BogusFakers.CreateOrder(OrderStatus.Cancelled);

        // Act
        var act = () => order.Finish(BogusFakers.UtcNow());

        // Assert
        act.Should().Throw<DomainException>().WithMessage("*Cancelled orders*");
    }
}
