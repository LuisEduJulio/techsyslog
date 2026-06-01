using Techsyslog.Application.Mappings;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Application.Mappings;
public class EntityMapperTests
{
    [Fact(DisplayName = "Mapear pedido para DTO deve incluir todos os campos principais")]
    public void ToDto_Order_ShouldMapAllFields()
    {
        // Arrange
        var order = BogusFakers.CreateOrder();

        // Act
        var dto = EntityMapper.ToDto(order);

        // Assert
        dto.Id.Should().Be(order.Id);
        dto.OrderNumber.Should().Be(order.OrderNumber);
        dto.Items.Should().HaveCount(order.Items.Count);
        dto.Status.Should().Be(order.Status.ToString());
    }
    [Fact(DisplayName = "Mapear notificação para DTO deve refletir o indicador de lida")]
    public void ToDto_Notification_ShouldReflectReadFlag()
    {
        // Arrange
        var notification = BogusFakers.CreateNotification();

        // Act
        var read = EntityMapper.ToDto(notification, isRead: true);
        var unread = EntityMapper.ToDto(notification, isRead: false);

        // Assert
        read.IsRead.Should().BeTrue();
        unread.IsRead.Should().BeFalse();
    }
    [Fact(DisplayName = "Mapear usuário para DTO deve incluir identidade e e-mail")]
    public void ToDto_User_ShouldMapIdentity()
    {
        // Arrange
        var user = BogusFakers.CreateUser();

        // Act
        var dto = EntityMapper.ToDto(user);

        // Assert
        dto.Id.Should().Be(user.Id);
        dto.Email.Should().Be(user.Email);
    }
}