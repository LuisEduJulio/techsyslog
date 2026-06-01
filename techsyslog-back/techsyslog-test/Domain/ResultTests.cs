using Techsyslog.Domain.Common;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Domains;

public class ResultTests
{
    [Fact(DisplayName = "Result.Ok deve retornar sucesso com dados e mensagem")]
    public void Ok_ShouldReturnSuccessWithData()
    {
        // Arrange
        var data = BogusFakers.Description();
        var message = BogusFakers.Description();

        // Act
        var result = Result<string>.Ok(data, message);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().Be(data);
        result.Message.Should().Be(message);
    }
    [Fact(DisplayName = "Result.Fail deve retornar falha sem dados")]
    public void Fail_ShouldReturnFailureWithoutData()
    {
        // Arrange
        var message = BogusFakers.Description();

        // Act
        var result = Result<int>.Fail(message);

        // Assert
        result.Success.Should().BeFalse();
        result.Data.Should().Be(default(int));
        result.Message.Should().Be(message);
    }
}
