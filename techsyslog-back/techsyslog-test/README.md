# techsyslog-test

Projeto de testes unitários do Techsyslog.

## Stack

- **xUnit** – framework de testes
- **Bogus** – geração de dados fake (locale `pt_BR`)
- **Moq** – mocks de repositórios e serviços
- **FluentAssertions** – asserções legíveis
- **Coverlet** – cobertura com meta mínima de **90%** em `techsyslog-domain` e `techsyslog-application`

## Padrão AAA e Bogus

Todos os testes seguem **Arrange → Act → Assert**, com comentários explícitos nas regiões.

**Nomes dos testes:** cada caso usa `[Fact(DisplayName = "descrição em português")]` para aparecer legível no Test Explorer (xUnit 2).

```csharp
[Fact(DisplayName = "Cadastro de usuário com e-mail novo deve persistir o usuário")]
public async Task RegisterUser_WithNewEmail_ShouldPersistUser()
```

**Dados de entrada:** use sempre `BogusFakers` (`Fakers/BogusFakers.cs`) — commands, queries, entidades e valores escalares são gerados aleatoriamente (locale `pt_BR`). Evite literais nos testes; quando precisar alinhar mock e command, gere uma vez no Arrange e reutilize a mesma instância.

```csharp
// Arrange
var command = BogusFakers.RegisterUserCommand();
var hasher = new Mock<IPasswordHasher>();
hasher.Setup(h => h.Hash(command.Password)).Returns(BogusFakers.PasswordHashPlaceholder());

// Act
var result = await sut.Handle(command, CancellationToken.None);
```

## Executar

```bash
dotnet test techsyslog-test/techsyslog-test.csproj -c Release
```

Com cobertura (mínimo 90% em domain + application):

```bash
dotnet test techsyslog-test/techsyslog-test.csproj -c Release --settings techsyslog-test/coverlet.runsettings --collect:"XPlat Code Coverage"
```

Relatório gerado em `techsyslog-test/TestResults/coverage.cobertura.xml`.

## Estrutura

| Pasta | Conteúdo |
|-------|----------|
| `Fakers/` | Fábricas Bogus para entidades e commands |
| `Domains/` | Testes de entidades e value objects |
| `Application/` | Handlers, validators, behaviors e mappers |
