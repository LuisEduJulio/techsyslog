using FluentValidation;
using MediatR;
using Techsyslog.Application.Behaviors;
using Techsyslog.Domain.Common;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Application.Behaviors;
public sealed record SampleRequest(string Name) : IRequest<Result<string>>;
public sealed class SampleRequestValidator : AbstractValidator<SampleRequest>
{
    public SampleRequestValidator() => RuleFor(x => x.Name).NotEmpty();
}
public class ValidationBehaviorTests
{
    [Fact(DisplayName = "Comportamento de validação com falha deve retornar Result.Fail")]
    public async Task Handle_WhenValidationFails_ShouldReturnResultFail()
    {
        // Arrange
        var validators = new IValidator<SampleRequest>[] { new SampleRequestValidator() };
        var behavior = new ValidationBehavior<SampleRequest, Result<string>>(validators);
        RequestHandlerDelegate<Result<string>> next = () => Task.FromResult(Result<string>.Ok(BogusFakers.SampleRequestName()));

        // Act
        var result = await behavior.Handle(
            new SampleRequest(BogusFakers.EmptySampleRequestName()),
            next,
            CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().NotBeNullOrWhiteSpace();
    }
    [Fact(DisplayName = "Comportamento de validação com sucesso deve executar o próximo handler")]
    public async Task Handle_WhenValidationPasses_ShouldInvokeNext()
    {
        // Arrange
        var validators = new IValidator<SampleRequest>[] { new SampleRequestValidator() };
        var behavior = new ValidationBehavior<SampleRequest, Result<string>>(validators);
        var expected = BogusFakers.SampleRequestName();
        var nextCalled = false;
        RequestHandlerDelegate<Result<string>> next = () =>
        {
            nextCalled = true;
            return Task.FromResult(Result<string>.Ok(expected));
        };

        // Act
        var result = await behavior.Handle(new SampleRequest(expected), next, CancellationToken.None);

        // Assert
        nextCalled.Should().BeTrue();
        result.Success.Should().BeTrue();
        result.Data.Should().Be(expected);
    }
    [Fact(DisplayName = "Comportamento sem validadores deve executar o próximo handler diretamente")]
    public async Task Handle_WhenNoValidators_ShouldInvokeNextDirectly()
    {
        // Arrange
        var behavior = new ValidationBehavior<SampleRequest, Result<string>>([]);
        var expected = BogusFakers.SampleRequestName();
        RequestHandlerDelegate<Result<string>> next = () => Task.FromResult(Result<string>.Ok(expected));

        // Act
        var result = await behavior.Handle(
            new SampleRequest(BogusFakers.EmptySampleRequestName()),
            next,
            CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().Be(expected);
    }
}