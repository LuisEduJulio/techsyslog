using Moq;
using Techsyslog.Application.Abstractions;
using Techsyslog.Application.Auth.Login;
using Techsyslog.Application.Auth.RegisterUser;
using Techsyslog.Domain.Repositories;
using Techsyslog.Test.Fakers;

namespace Techsyslog.Test.Application.Auth;
public class AuthHandlersTests
{
    [Fact(DisplayName = "Login com credenciais válidas deve retornar token de autenticação")]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var command = BogusFakers.LoginCommand();
        var user = BogusFakers.CreateUser(command.Email);
        var token = BogusFakers.AuthTokenDto(user);
        var userRepo = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        var jwt = new Mock<IJwtTokenService>();
        userRepo.Setup(r => r.GetByEmailAsync(command.Email.Trim().ToLowerInvariant(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        hasher.Setup(h => h.Verify(command.Password, user.PasswordHash)).Returns(true);
        jwt.Setup(j => j.GenerateToken(user.Id, user.Name, user.Email, user.CreatedAtUtc)).Returns(token);
        var sut = new LoginCommandHandler(userRepo.Object, hasher.Object, jwt.Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.AccessToken.Should().Be(token.AccessToken);
    }

    [Fact(DisplayName = "Login com senha inválida deve falhar")]
    public async Task Login_WithInvalidPassword_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.LoginCommand();
        var user = BogusFakers.CreateUser(command.Email);
        var userRepo = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        userRepo.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(user);
        hasher.Setup(h => h.Verify(command.Password, It.IsAny<string>())).Returns(false);
        var sut = new LoginCommandHandler(userRepo.Object, hasher.Object, new Mock<IJwtTokenService>().Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact(DisplayName = "Cadastro de usuário com e-mail já existente deve falhar")]
    public async Task RegisterUser_WhenEmailExists_ShouldFail()
    {
        // Arrange
        var command = BogusFakers.RegisterUserCommand();
        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var sut = new RegisterUserCommandHandler(userRepo.Object, new Mock<IPasswordHasher>().Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Contain("already registered");
    }

    [Fact(DisplayName = "Cadastro de usuário com e-mail novo deve persistir o usuário")]
    public async Task RegisterUser_WithNewEmail_ShouldPersistUser()
    {
        // Arrange
        var command = BogusFakers.RegisterUserCommand();
        var userRepo = new Mock<IUserRepository>();
        var hasher = new Mock<IPasswordHasher>();
        userRepo.Setup(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns(BogusFakers.PasswordHashPlaceholder());
        var sut = new RegisterUserCommandHandler(userRepo.Object, hasher.Object);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        userRepo.Verify(r => r.AddAsync(It.IsAny<Techsyslog.Domain.Entities.User>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
