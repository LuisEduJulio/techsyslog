using Techsyslog.Application.Auth.Login;
using Techsyslog.Application.Auth.RegisterUser;
using Techsyslog.Application.Orders.CreateOrder;
using Techsyslog.Application.Products.CreateProduct;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Application.Validators;

public class FluentValidationTests
{
    [Fact(DisplayName = "Validador de criar pedido com WhatsApp inválido deve retornar erro")]
    public void CreateOrderValidator_WithInvalidWhatsApp_ShouldHaveError()
    {
        var validator = new CreateOrderCommandValidator();
        var command = BogusFakers.CreateOrderCommand() with
        {
            WhatsAppPhone = BogusFakers.InvalidWhatsAppPhone()
        };

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateOrderCommand.WhatsAppPhone));
    }

    [Fact(DisplayName = "Validador de criar pedido sem itens deve retornar erro")]
    public void CreateOrderValidator_WithEmptyItems_ShouldHaveError()
    {
        // Arrange
        var validator = new CreateOrderCommandValidator();
        var command = BogusFakers.CreateOrderCommandEmptyItems();

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
    [Fact(DisplayName = "Validador de login com e-mail inválido deve retornar erro")]
    public void LoginValidator_WithInvalidEmail_ShouldHaveError()
    {
        // Arrange
        var validator = new LoginCommandValidator();
        var command = BogusFakers.LoginCommandWithInvalidEmail();

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
    [Fact(DisplayName = "Validador de cadastro com senha curta deve retornar erro")]
    public void RegisterUserValidator_WithShortPassword_ShouldHaveError()
    {
        // Arrange
        var validator = new RegisterUserCommandValidator();
        var command = BogusFakers.RegisterUserCommandWithShortPassword();

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
    [Fact(DisplayName = "Validador de criar produto com valor zero deve retornar erro")]
    public void CreateProductValidator_WithZeroValue_ShouldHaveError()
    {
        // Arrange
        var validator = new CreateProductCommandValidator();
        var command = BogusFakers.CreateProductCommandWithZeroValue();

        // Act
        var result = validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
