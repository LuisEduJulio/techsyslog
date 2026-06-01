# TechsysLog — Backend

API REST de controle de pedidos, produtos, entregas e notificações em tempo real.

**.NET 9** · **MongoDB 7** · **JWT** · **SignalR** · **Docker**

---

## Sumário

1. [Arquitetura, Padrões e Princípios](#1-arquitetura-padrões-e-princípios)
2. [Versão e Bibliotecas](#2-versão-e-bibliotecas)
3. [Como Iniciar](#3-como-iniciar)
4. [Estrutura de Pastas](#4-estrutura-de-pastas)
5. [Modelagem de Dados](#5-modelagem-de-dados)

---

## 1. Arquitetura, Padrões e Princípios

### Clean Architecture em camadas

O projeto é organizado em quatro camadas com dependência unidirecional — as camadas internas nunca conhecem as externas.

```
┌──────────────────────────────────────┐
│           API                        │  Controllers, Hubs, Middleware, Swagger
├──────────────────────────────────────┤
│        Application                   │  CQRS, Handlers, Validators, DTOs
├──────────────────────────────────────┤
│          Domain                      │  Entidades, VOs, Regras, Repositórios (contratos)
├──────────────────────────────────────┤
│       Infrastructure                 │  MongoDB, JWT, ViaCEP, SignalR notifier
└──────────────────────────────────────┘
```

| Camada | Responsabilidade |
|--------|------------------|
| **API** | Receber HTTP/WebSocket, rotear para MediatR, devolver JSON, autenticar JWT |
| **Application** | Orquestrar o fluxo: validar, chamar domínio, persistir, notificar em tempo real |
| **Domain** | Encapsular as regras de negócio — sem dependência externa |
| **Infrastructure** | Implementar contratos: MongoDB, BCrypt, geração de JWT, ViaCEP |

### Padrões utilizados

#### DDD — Domain-Driven Design

- **Aggregate Root:** `Order` controla itens, status e valor total; alterações passam por métodos de domínio.
- **Entities:** `Order`, `Product`, `User`, `Notification`, `NotificationReadLog`.
- **Value Objects:** `DeliveryAddress`, `OrderItem`, `WhatsAppPhone` (imutáveis, validados na criação).
- **Repository:** interfaces (`IOrderRepository`, `IProductRepository`, etc.) no Domain; implementação na Infra.

#### CQRS — Command Query Responsibility Segregation

Operações de escrita e leitura separadas via **MediatR**:

| Commands (escrita) | Queries (leitura) |
|--------------------|-------------------|
| `CreateOrderCommand` | `GetAllOrdersQuery` |
| `UpdateOrderCommand` | `GetOrderByIdQuery` |
| `StartAttendanceCommand` | `SearchOrdersQuery` |
| `RejectOrderCommand` | `ListOrdersForDeliverySelectQuery` |
| `RegisterDeliveryCommand` | `GetAllProductsQuery` |
| `CreateProductCommand` | `GetProductByIdQuery` |
| `UpdateProductCommand` | `SearchProductsQuery` |
| `RegisterUserCommand` | `GetNotificationsQuery` |
| `LoginCommand` | `GetDashboardSummaryQuery` |
| `MarkNotificationAsReadCommand` | `GetAddressByCepQuery` |
| `ValidateDeliveryAddressCommand` | |

#### Result Pattern

Fluxos de erro esperados (não encontrado, estoque insuficiente, regra de negócio) retornam `Result<T>` em vez de lançar exceções para o cliente, mantendo o fluxo explícito.

```json
{
  "success": true,
  "message": "Order created successfully.",
  "data": { }
}
```

#### Pipeline MediatR

Todo comando e query passa pela cadeia antes do handler:

```
Requisição
    ↓
ValidationBehavior   → FluentValidation; retorna Result.Fail sem chamar o handler
    ↓
Handler              → executa a lógica de negócio
```

#### Notificações em tempo real (SignalR)

Após criar pedido ou registrar entrega, a Application publica eventos via `IRealTimeNotifier` → `SignalRRealTimeNotifier` no Hub `/hubs/notifications`. O JWT é aceito na query string `access_token` para conexões WebSocket.

### Regras de negócio principais

| Regra | Onde |
|-------|------|
| Pedido exige ao menos um item | `Order.Create` / validators |
| Número do pedido gerado automaticamente (ex.: `ABC1234`) | `CreateOrderCommandHandler` |
| Estoque decrementado ao criar pedido; restaurado ao editar itens | Handlers de Order + `Product` |
| Apenas pedidos `Pending` podem ser editados | `UpdateOrderCommandHandler` |
| Transições de status: `Pending` → `InAttendance` → `Finished` / `Cancelled` | Métodos em `Order` |
| WhatsApp: celular BR (DDD + 9 dígitos), armazenado como `55` + 11 dígitos | `WhatsAppPhone` VO |
| CEP consultado via ViaCEP; endereço normalizado no domínio | `ViaCepLookupService` |
| E-mail de usuário único | índice MongoDB `email_unique` |
| EAN de produto único | índice MongoDB `ean_unique` |
| Número de pedido único | índice MongoDB `order_number_unique` |

**Status do pedido (`OrderStatus`):**

| Valor | Significado |
|-------|-------------|
| `Pending` | Aguardando atendimento |
| `InAttendance` | Em atendimento |
| `Finished` | Entregue / finalizado |
| `Cancelled` | Cancelado |

### Princípios aplicados

| Princípio | Onde |
|-----------|------|
| Single Responsibility | Cada handler faz uma operação; behaviors tratam validação |
| Open/Closed | Novos handlers/validators sem alterar os existentes |
| Dependency Inversion | Domain define interfaces; Infra implementa |
| Separation of Concerns | API sem lógica de negócio; domínio sem MongoDB |

---

## 2. Versão e Bibliotecas

### Runtime

| Tecnologia | Versão |
|------------|--------|
| .NET / C# | 9.0 |
| ASP.NET Core | 9.0 |
| MongoDB | 7 |

### Pacotes NuGet por camada

#### API

| Pacote | Versão | Função |
|--------|--------|--------|
| Swashbuckle.AspNetCore | 6.6.2 | Swagger / OpenAPI |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.0.0 | Autenticação JWT |

#### Application

| Pacote | Versão | Função |
|--------|--------|--------|
| MediatR | 12.2.0 | CQRS e pipeline |
| FluentValidation | 11.9.2 | Validação declarativa |
| FluentValidation.DependencyInjectionExtensions | 11.9.2 | Registro automático de validators |

#### Infrastructure

| Pacote | Versão | Função |
|--------|--------|--------|
| MongoDB.Driver | 2.28.0 | Persistência MongoDB |
| BCrypt.Net-Next | 4.0.3 | Hash de senhas |
| System.IdentityModel.Tokens.Jwt | 8.3.0 | Emissão e validação de tokens |
| Microsoft.Extensions.Http | 9.0.0 | Cliente HTTP ViaCEP |

#### Test (`techsyslog-test`)

| Pacote | Versão | Função |
|--------|--------|--------|
| xunit | 2.9.2 | Framework de testes |
| FluentAssertions | 8.2.0 | Asserções legíveis |
| Moq | 4.20.72 | Mocks |
| Bogus | 35.6.1 | Dados fictícios |
| coverlet.collector | 6.0.4 | Cobertura de código |

---

## 3. Como Iniciar

### Pré-requisitos

- .NET SDK 9.0+
- Docker Desktop com Compose v2 (opcional)

### Opção A — Tudo no Docker (recomendado)

Na pasta `techsyslog-back`:

```bash
docker compose up --build
```

| Serviço | Endereço |
|---------|----------|
| API + Swagger | http://localhost:8080/swagger |
| MongoDB | mongodb://localhost:27017 |

Parar e manter volumes:

```bash
docker compose down
```

Parar e remover volumes:

```bash
docker compose down -v
```

### Opção B — API local + MongoDB no Docker

1. Subir apenas o MongoDB:

```bash
docker compose up -d mongo --wait
```

2. Rodar a API:

```bash
dotnet run --project techsyslog-api/techsyslog-api.csproj
```

| Recurso | URL |
|---------|-----|
| Swagger | http://localhost:5080/swagger |
| SignalR Hub | http://localhost:5080/hubs/notifications |

### Configuração

Arquivos: `techsyslog-api/appsettings.json` e `appsettings.Development.json`.

| Chave | Padrão | Descrição |
|-------|--------|-----------|
| `Mongo:ConnectionString` | `mongodb://localhost:27017` | URI do MongoDB |
| `Mongo:DatabaseName` | `techsyslog` | Nome da base |
| `Mongo:UsersCollection` | `users` | Coleção de usuários |
| `Mongo:OrdersCollection` | `orders` | Coleção de pedidos |
| `Mongo:ProductsCollection` | `products` | Coleção de produtos |
| `Mongo:NotificationsCollection` | `notifications` | Notificações |
| `Mongo:NotificationReadLogsCollection` | `notification_read_logs` | Leituras por usuário |
| `Jwt:Secret` | *(appsettings)* | Chave de assinatura (mín. 32 caracteres) |
| `Jwt:Issuer` | `techsyslog-api` | Emissor do token |
| `Jwt:Audience` | `techsyslog-front` | Audiência |
| `Jwt:ExpirationHours` | `8` | Validade do JWT |

Variáveis de ambiente usam `__` no lugar de `:` (padrão ASP.NET Core):

```bash
Mongo__ConnectionString=mongodb://mongo:27017
Jwt__Secret=Sua-Chave-Secreta-Com-Pelo-Menos-32-Caracteres
```

### Executar os testes

```bash
dotnet test techsyslog.sln -c Release
```

### Endpoints disponíveis

Rotas públicas (sem JWT):

| Método | Rota | Descrição | Sucesso |
|--------|------|-----------|---------|
| POST | `/api/auth/register` | Cadastro de usuário | 201 |
| POST | `/api/auth/login` | Login (retorna JWT) | 200 |

Rotas autenticadas (`Authorization: Bearer {token}`):

| Método | Rota | Descrição | Sucesso |
|--------|------|-----------|---------|
| GET | `/api/dashboard/summary` | Resumo do painel | 200 |
| GET | `/api/products` | Lista produtos | 200 |
| GET | `/api/products/search` | Busca paginada | 200 |
| GET | `/api/products/{id}` | Produto por ID | 200 / 404 |
| POST | `/api/products` | Cria produto | 201 |
| PUT | `/api/products/{id}` | Atualiza produto | 200 |
| GET | `/api/orders` | Lista pedidos | 200 |
| GET | `/api/orders/search` | Busca paginada | 200 |
| GET | `/api/orders/delivery-select` | Pedidos para seleção de entrega | 200 |
| GET | `/api/orders/{id}` | Pedido por ID | 200 / 404 |
| POST | `/api/orders` | Cria pedido | 201 |
| PUT | `/api/orders/{id}` | Atualiza pedido (somente `Pending`) | 200 |
| POST | `/api/orders/{id}/start-attendance` | Inicia atendimento | 200 |
| POST | `/api/orders/{id}/cancel` | Cancela pedido | 200 |
| POST | `/api/orders/deliveries` | Registra entrega | 200 |
| GET | `/api/addresses/cep/{zipCode}` | Consulta CEP (ViaCEP) | 200 |
| POST | `/api/addresses/validate` | Valida endereço de entrega | 200 |
| GET | `/api/notifications` | Notificações do usuário | 200 |
| POST | `/api/notifications/{id}/read` | Marca como lida | 200 |

Todas as respostas seguem o envelope `Result<T>`:

```json
{
  "success": true,
  "message": "Operation completed successfully.",
  "data": { }
}
```

---

## 4. Estrutura de Pastas

```
techsyslog-back/
│
├── techsyslog-domain/                   # Núcleo — sem dependências externas
│   ├── Common/
│   │   └── Result.cs                    # Result Pattern
│   ├── Entities/
│   │   ├── Order.cs                     # Aggregate root do pedido
│   │   ├── Product.cs
│   │   ├── User.cs
│   │   ├── Notification.cs
│   │   └── NotificationReadLog.cs
│   ├── Enums/
│   │   ├── OrderStatus.cs
│   │   ├── ProductStatus.cs
│   │   └── NotificationType.cs
│   ├── Exceptions/
│   │   └── DomainException.cs
│   ├── Orders/
│   │   ├── OrderCounts.cs
│   │   └── OrderDeliverySelectItem.cs
│   ├── Repositories/                    # Contratos — implementados na Infra
│   │   ├── IOrderRepository.cs
│   │   ├── IProductRepository.cs
│   │   ├── IUserRepository.cs
│   │   ├── INotificationRepository.cs
│   │   └── INotificationReadLogRepository.cs
│   └── ValueObjects/
│       ├── DeliveryAddress.cs
│       ├── OrderItem.cs
│       └── WhatsAppPhone.cs
│
├── techsyslog-application/              # Orquestração — depende apenas do Domain
│   ├── Abstractions/
│   │   ├── ICepLookupService.cs
│   │   ├── IJwtTokenService.cs
│   │   ├── IPasswordHasher.cs
│   │   └── IRealTimeNotifier.cs
│   ├── Behaviors/
│   │   └── ValidationBehavior.cs        # FluentValidation no pipeline MediatR
│   ├── Common/
│   │   └── WhatsAppPhoneValidation.cs
│   ├── Dtos/                            # Contratos de API (responses)
│   ├── Mappings/
│   │   └── EntityMapper.cs              # Entidade → DTO
│   ├── Requests/                        # Contratos de entrada HTTP
│   ├── Auth/                            # Register, Login
│   ├── Orders/                          # CRUD pedido, entrega, atendimento
│   ├── Products/
│   ├── Notifications/
│   ├── Addresses/                       # CEP e validação de endereço
│   ├── Dashboard/
│   └── DependencyInjection.cs
│
├── techsyslog-infra/                    # Detalhes técnicos
│   ├── Mongo/
│   │   ├── Documents/                   # Modelos BSON
│   │   ├── Mappings/
│   │   │   └── DocumentMapper.cs        # Entidade ↔ Document
│   │   ├── Repositories/
│   │   ├── MongoInitializerHostedService.cs  # Índices únicos na subida
│   │   └── MongoSettings.cs
│   ├── ExternalApis/
│   │   └── ViaCepLookupService.cs
│   ├── Security/
│   │   ├── JwtTokenService.cs
│   │   ├── BcryptPasswordHasher.cs
│   │   └── SignalRRealTimeNotifier.cs
│   └── DependencyInjection.cs
│
├── techsyslog-api/                      # Entrada HTTP
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── OrdersController.cs
│   │   ├── ProductsController.cs
│   │   ├── AddressesController.cs
│   │   ├── NotificationsController.cs
│   │   └── DashboardController.cs
│   ├── Hubs/
│   │   └── NotificationsHub.cs
│   ├── Middleware/
│   │   ├── ExceptionHandlingMiddleware.cs
│   │   └── ControllerLoggingMiddleware.cs
│   ├── appsettings.json
│   └── Program.cs
│
├── techsyslog-test/                     # Testes unitários
│   ├── Domain/
│   ├── Application/
│   └── Fakers/
│       └── BogusFakers.cs
│
├── docker-compose.yml
├── Dockerfile
└── techsyslog.sln
```

---

## 5. Modelagem de Dados

### Agregado `Order` (domínio)

```
Order (Aggregate Root)
├── Id                : Guid
├── OrderNumber       : string           ← único (índice MongoDB)
├── CustomerName      : string
├── WhatsAppPhone     : string           ← canônico 55 + DDD + celular
├── Description       : string
├── Value             : decimal          ← soma dos itens
├── DeliveryAddress   : DeliveryAddress  ← CEP, rua, número, bairro, cidade, UF
├── Items             : OrderItem[]
├── Status            : OrderStatus
├── FinishedAtUtc     : DateTime?
├── CreatedByUserId   : Guid
├── CreatedAtUtc      : DateTime
└── UpdatedAtUtc      : DateTime
```

### Documento MongoDB (`OrderDocument`)

Endereço desnormalizado em campos planos; itens embutidos em `items`.

```json
{
  "_id": "guid",
  "orderNumber": "ABC1234",
  "customerName": "Maria Silva",
  "whatsAppPhone": "5511999887766",
  "description": "Pedido mensal",
  "value": 150.00,
  "zipCode": "01310100",
  "street": "Avenida Paulista",
  "number": "1000",
  "neighborhood": "Bela Vista",
  "city": "São Paulo",
  "state": "SP",
  "items": [
    {
      "productId": "guid",
      "productName": "Produto A",
      "ean": "7891234567890",
      "quantity": 2,
      "unitPrice": 75.00
    }
  ],
  "status": 0,
  "finishedAtUtc": null,
  "createdByUserId": "guid",
  "createdAtUtc": "2026-06-01T12:00:00Z",
  "updatedAtUtc": "2026-06-01T12:00:00Z"
}
```

**Índices criados na inicialização:**

| Coleção | Índice | Campo(s) |
|---------|--------|----------|
| `users` | `email_unique` | `email` |
| `orders` | `order_number_unique` | `orderNumber` |
| `products` | `ean_unique` | `ean` |
| `notification_read_logs` | `user_notification_unique` | `userId` + `notificationId` |

### DTO de resposta do pedido (`OrderResponseDto`)

```json
{
  "id": "guid",
  "orderNumber": "ABC1234",
  "customerName": "Maria Silva",
  "whatsAppPhone": "5511999887766",
  "whatsAppPhoneFormatted": "(11) 99988-7766",
  "description": "Pedido mensal",
  "value": 150.00,
  "deliveryAddress": {
    "zipCode": "01310-100",
    "street": "Avenida Paulista",
    "number": "1000",
    "neighborhood": "Bela Vista",
    "city": "São Paulo",
    "state": "SP"
  },
  "items": [
    {
      "productId": "guid",
      "productName": "Produto A",
      "ean": "7891234567890",
      "quantity": 2,
      "unitPrice": 75.00,
      "totalPrice": 150.00
    }
  ],
  "status": "Pending",
  "finishedAtUtc": null,
  "createdByUserId": "guid",
  "createdAtUtc": "2026-06-01T12:00:00Z",
  "updatedAtUtc": "2026-06-01T12:00:00Z"
}
```
