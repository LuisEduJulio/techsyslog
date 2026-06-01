using Techsyslog.Application.Mappings;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Application.Mappings;

public class EntityMapperExtendedTests
{
    [Fact(DisplayName = "Mapear produto para DTO deve expor status como texto")]
    public void ToDto_Product_ShouldMapStatusAsString()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();

        // Act
        var dto = EntityMapper.ToDto(product);

        // Assert
        dto.Ean.Should().Be(product.Ean);
        dto.Status.Should().Be(product.Status.ToString());
    }
    [Fact(DisplayName = "Mapear item de pedido para DTO deve incluir preço total")]
    public void ToDto_OrderItem_ShouldCalculateTotalInDto()
    {
        // Arrange
        var item = BogusFakers.CreateOrderItem(quantity: 3, unitPrice: 7.5m);

        // Act
        var dto = EntityMapper.ToDto(item);

        // Assert
        dto.TotalPrice.Should().Be(22.5m);
        dto.Quantity.Should().Be(3);
    }
}