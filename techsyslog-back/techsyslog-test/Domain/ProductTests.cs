using Techsyslog.Domain.Enums;
using Techsyslog.Domain.Exceptions;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class ProductTests
{
    [Fact(DisplayName = "Criação de produto com dados válidos deve ficar com status ativo")]
    public void Create_WithValidData_ShouldBeActive()
    {
        // Arrange
        var stock = BogusFakers.Stock(1, 100);

        // Act
        var product = BogusFakers.CreateProduct(stock: stock);

        // Assert
        product.Status.Should().Be(ProductStatus.Active);
        product.Stock.Should().Be(stock);
    }
    [Fact(DisplayName = "Decrementar estoque com quantidade disponível deve reduzir o estoque")]
    public void DecrementStock_WithSufficientStock_ShouldReduceStock()
    {
        // Arrange
        var initialStock = BogusFakers.Stock(10, 50);
        var decrement = BogusFakers.Quantity(1, initialStock - 1);
        var product = BogusFakers.CreateProduct(stock: initialStock);

        // Act
        product.DecrementStock(decrement);

        // Assert
        product.Stock.Should().Be(initialStock - decrement);
    }
    [Fact(DisplayName = "Decrementar estoque acima do disponível deve lançar exceção")]
    public void DecrementStock_WithInsufficientStock_ShouldThrow()
    {
        // Arrange
        var stock = BogusFakers.Stock(1, 5);
        var requested = BogusFakers.Quantity(stock + 1, stock + 10);
        var product = BogusFakers.CreateProduct(stock: stock);

        // Act
        var act = () => product.DecrementStock(requested);

        // Assert
        act.Should().Throw<DomainException>().WithMessage("*Insufficient stock*");
    }
    [Fact(DisplayName = "Atualizar produto com valor inválido deve lançar exceção")]
    public void Update_WithInvalidValue_ShouldThrow()
    {
        // Arrange
        var product = BogusFakers.CreateProduct();
        var invalidValue = -BogusFakers.ProductValue();

        // Act
        var act = () => product.Update(product.Ean, product.Name, invalidValue, product.Stock, product.Status);

        // Assert
        act.Should().Throw<DomainException>().WithMessage("Product value must be greater than zero.");
    }
}
