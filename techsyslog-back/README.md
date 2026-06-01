# TechsysLog — Backend

API REST de controle de pedidos, produtos, entregas e notificações em tempo real.

**.NET 9** · **MongoDB 7** · **Redis 7** · **JWT** · **SignalR** · **Docker**

---

## Sumário

1. [Arquitetura da API](#1-arquitetura-da-api)
2. [Versão e Bibliotecas](#2-versão-e-bibliotecas)
3. [Como Iniciar](#3-como-iniciar)
4. [Estrutura de Pastas](#4-estrutura-de-pastas)
5. [Modelagem de Dados](#5-modelagem-de-dados)
6. [Cache Redis](#6-cache-redis)

---

## 1. Arquitetura da API

A API segue **Clean Architecture** com **CQRS**, **DDD** tático e contratos explícitos entre camadas. Controllers e Hubs são finos: recebem HTTP/WebSocket, disparam comandos ou queries via **MediatR** e devolvem `Result<T>` em JSON.

### 1.1 Visão e fluxo da API

```mermaid
sequenceDiagram
    participant Client as Cliente (Front / Swagger)
    participant API as techsyslog-api
    participant MediatR as MediatR Pipeline
    participant App as Application Handler
    participant Dom as Domain
    participant Infra as Infrastructure

    Client->>API: HTTP POST/GET + JWT
    API->>MediatR: Send(Command|Query)
    MediatR->>MediatR: ValidationBehavior (FluentValidation)
    MediatR->>App: Handler
    App->>Dom: Entidades / VOs / regras
    App->>Infra: Repositórios / Cache / ViaCEP / JWT
    Infra-->>App: Persistência / cache
    App-->>API: Result T
    API-->>Client: JSON { success, message, data }
    App->>API: IRealTimeNotifier (opcional)
    API-->>Client: SignalR (OrderCreated / DeliveryRegistered)
```

| Etapa | Componente | Papel |
|-------|------------|-------|
| Entrada | `Controllers`, `NotificationsHub` | Rotas REST, autenticação JWT, Swagger |
| Orquestração | `Commands` / `Queries` + `Handlers` | Caso de uso por operação (CQRS) |
| Validação | `ValidationBehavior` + `*Validator` | Regras de entrada antes do handler |
| Domínio | `Entities`, `ValueObjects` | Invariantes e transições de estado |
| Saída | `DTOs` + `EntityMapper` | Contrato JSON estável para o cliente |
| Infra | `*MongoRepository`, `RedisCacheService` | MongoDB, Redis, serviços externos |

### 1.2 Clean Architecture (camadas e dependências)

Dependência sempre **para dentro**: Domain não referencia Application, API ou Infrastructure.

```
                    ┌─────────────────────────────────────────┐
                    │              techsyslog-api              │
                    │  Controllers · Hubs · Middleware · JWT   │
                    └────────────────────┬────────────────────┘
                                         │ MediatR / DI
                    ┌────────────────────▼────────────────────┐
                    │         techsyslog-application           │
                    │  Commands · Queries · Handlers · DTOs    │
                    │  Validators · Behaviors · Abstractions   │
                    └────────────┬───────────────┬────────────┘
                                 │               │
              ┌──────────────────▼───┐    ┌──────▼──────────────────┐
              │   techsyslog-domain   │    │   techsyslog-infra      │
              │ Entities · VOs · Enums│◄───│ Repositories · Mongo    │
              │ Repository interfaces │    │ Redis · JWT · ViaCEP    │
              │ Result · DomainException│   │ BCrypt · SignalR impl  │
              └───────────────────────┘    └─────────────────────────┘
```

| Camada | Projeto | Responsabilidade |
|--------|---------|------------------|
| **API** | `techsyslog-api` | Adaptador HTTP/WebSocket; sem regra de negócio |
| **Application** | `techsyslog-application` | Casos de uso (handlers), validação, mapeamento, cache |
| **Domain** | `techsyslog-domain` | Modelo de negócio puro; contratos de persistência |
| **Infrastructure** | `techsyslog-infra` | Detalhes técnicos (MongoDB, Redis, segurança, integrações) |

### 1.3 Padrões arquiteturais

| Padrão | Aplicação no projeto |
|--------|----------------------|
| **Clean Architecture** | Quatro projetos; regras no centro (Domain) |
| **CQRS** | Commands (escrita) e Queries (leitura) separados via MediatR |
| **DDD tático** | Aggregates, entities, value objects, repository interfaces |
| **Layered architecture** | API → Application → Domain ← Infrastructure |
| **Ports and adapters** | `IOrderRepository`, `ICacheService`, `ICepLookupService` como portas; Infra como adaptadores |
| **Cache-aside** | Queries de produtos/pedidos leem Redis antes do MongoDB ([seção 6](#6-cache-redis)) |

### 1.4 Design patterns (GoF e convenções .NET)

| Pattern | Onde | Finalidade |
|---------|------|------------|
| **Mediator** | MediatR (`IMediator.Send`) | Desacoplar controller do handler |
| **Pipeline / Chain of Responsibility** | `ValidationBehavior<TRequest,TResponse>` | Validar antes do handler |
| **Repository** | `I*Repository` (Domain) + `*MongoRepository` (Infra) | Abstrair persistência |
| **Factory Method** | `Order.Create`, `Product.Create`, `WhatsAppPhone.Create` | Criação válida de agregados/VOs |
| **Value Object** | `DeliveryAddress`, `OrderItem`, `WhatsAppPhone` | Imutabilidade e validação na criação |
| **Result / Response envelope** | `Result<T>` | Erros de negócio sem exceção HTTP |
| **DTO** | `*ResponseDto`, `PagedResultDto` | Contrato de API estável |
| **Mapper** | `EntityMapper`, `DocumentMapper` | Domain ↔ DTO ↔ Document |
| **Strategy** | `ICepLookupService` / `ViaCepLookupService` | Troca de provedor de CEP |
| **Adapter** | `SignalRRealTimeNotifier` implementa `IRealTimeNotifier` | SignalR na API, interface na Application |
| **Decorator** | `RedisCacheService` em torno de leituras (via handler) | Cache transparente nas queries |
| **Hosted Service** | `MongoInitializerHostedService` | Índices únicos na subida da API |
| **Options** | `MongoSettings`, `RedisSettings`, `JwtSettings` | Configuração tipada (`IOptions<T>`) |

### 1.5 Modelos por camada

Cada camada usa um tipo de modelo adequado ao seu papel — **não** se expõe entidade de domínio nem documento BSON na API.

#### Domain (`techsyslog-domain`)

| Tipo | Exemplos | Características |
|------|----------|-----------------|
| **Entities** | `Order`, `Product`, `User`, `Notification`, `NotificationReadLog` | Identidade (`Guid`); métodos de negócio (`StartAttendance`, `Cancel`, `DecrementStock`) |
| **Aggregate Root** | `Order` | Controla itens, status, valor total e transições |
| **Value Objects** | `DeliveryAddress`, `OrderItem`, `WhatsAppPhone` | Imutáveis; validados em `Create` |
| **Enums** | `OrderStatus`, `ProductStatus`, `NotificationType` | Estados e classificações |
| **Read models (domínio)** | `OrderCounts`, `OrderDeliverySelectItem` | Projeções para consultas específicas |
| **Contratos** | `IOrderRepository`, `IProductRepository`, … | Persistência definida pelo domínio |
| **Comum** | `Result<T>`, `DomainException` | Resposta tipada e falhas de regra |

#### Application (`techsyslog-application`)

| Tipo | Pasta / convenção | Uso |
|------|-------------------|-----|
| **Commands** | `{Feature}/{Action}/*Command.cs` | Escrita (`CreateOrderCommand`, `UpdateProductCommand`) |
| **Queries** | `{Feature}/{Action}/*Query.cs` | Leitura (`SearchOrdersQuery`, `GetProductByIdQuery`) |
| **Handlers** | `*CommandHandler`, `*QueryHandler` | Implementam `IRequestHandler<TRequest, Result<T>>` |
| **Validators** | `*Validator` (FluentValidation) | Validação de entrada no pipeline |
| **Requests** | `Requests/` | Payload HTTP recebido pelo controller (`CreateOrderRequest`) |
| **DTOs (responses)** | `Dtos/` | Resposta JSON (`OrderResponseDto`, `ProductResponseDto`, `PagedResultDto<T>`) |
| **Abstractions** | `Abstractions/` | Portas (`ICacheService`, `IRealTimeNotifier`, `ICepLookupService`) |
| **Caching** | `Caching/CacheKeys`, `CacheInvalidation` | Chaves e invalidação Redis |

**DTOs de resposta:**

| DTO | Descrição |
|-----|-----------|
| `OrderResponseDto` | Pedido completo com endereço e itens |
| `ProductResponseDto` | Produto (EAN, estoque, status) |
| `OrderItemDto` | Item dentro do pedido |
| `DeliveryAddressDto` | Endereço formatado |
| `PagedResultDto<T>` | Lista paginada + `total` |
| `OrderSelectItemDto` | Resumo para seleção de entrega |
| `NotificationResponseDto` | Notificação + flag `isRead` |
| `DashboardSummaryDto` | Totais do painel |
| `AuthTokenDto` / `UserResponseDto` | Login e cadastro |
| `CepAddressResponseDto` | Retorno ViaCEP |

#### Infrastructure (`techsyslog-infra`)

| Tipo | Exemplos | Uso |
|------|----------|-----|
| **Documents (BSON)** | `OrderDocument`, `ProductDocument`, `UserDocument` | Modelo de persistência MongoDB |
| **Embeddables** | `OrderItemDocument` | Itens embutidos em `OrderDocument` |
| **Mappers** | `DocumentMapper` | Entity ↔ Document |
| **Repositories** | `OrderMongoRepository`, `ProductMongoRepository` | Implementação dos contratos do Domain |
| **Serviços** | `RedisCacheService`, `JwtTokenService`, `ViaCepLookupService` | Cache, token, CEP |

#### API (`techsyslog-api`)

| Tipo | Exemplos | Uso |
|------|----------|-----|
| **Controllers** | `OrdersController`, `ProductsController`, `AuthController` | Rotas REST; delegam ao `IMediator` |
| **Hub** | `NotificationsHub` | WebSocket SignalR (`/hubs/notifications`) |
| **Middleware** | `ExceptionHandlingMiddleware`, `ControllerLoggingMiddleware` | Erros globais e log |
| **Notifier** | `SignalRRealTimeNotifier` | Implementação de `IRealTimeNotifier` |

### 1.6 DDD — bounded context e agregados

| Conceito DDD | Implementação |
|--------------|---------------|
| **Aggregate Root** | `Order` — único ponto de alteração de itens e status |
| **Entity** | `Product`, `User`, `Notification`, … com `Id` |
| **Value Object** | Endereço, item de pedido, telefone WhatsApp |
| **Domain Service** | Lógica em handlers + VOs (sem serviço de domínio separado) |
| **Repository** | Interface no Domain; Mongo na Infra |
| **Ubiquitous Language** | `Pending`, `InAttendance`, `RegisterDelivery`, `StartAttendance` |

Transição de status do pedido (máquina de estados no domínio):

```
Pending ──StartAttendance──► InAttendance ──Finish──► Finished
   │                              │
   └────────── Cancel ────────────┴──── Cancel ────► Cancelled
```

### 1.7 CQRS — comandos e queries

Operações separadas; cada uma com handler dedicado:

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

**Pipeline MediatR:**

```
HTTP Request
    → Controller.Send(Command|Query)
    → ValidationBehavior (FluentValidation → Result.Fail se inválido)
    → Handler (domínio + repositórios + cache + notificador)
    → Result<T> → JSON
```

### 1.8 Result Pattern e contrato HTTP

Erros esperados (não encontrado, estoque insuficiente, regra de negócio) retornam `Result<T>` — em geral com HTTP 200 e `success: false`, mantendo o fluxo explícito no cliente.

```json
{
  "success": true,
  "message": "Order created successfully.",
  "data": { }
}
```

### 1.9 Integrações e cache

| Recurso | Padrão | Detalhe |
|---------|--------|---------|
| **SignalR** | Observer / pub-sub | `IRealTimeNotifier` → Hub `/hubs/notifications`; JWT via `access_token` na query |
| **Redis** | Cache-aside | TTL 5 min em queries de produtos/pedidos; ver [seção 6](#6-cache-redis) |
| **ViaCEP** | Adapter HTTP | `GET /api/addresses/cep/{zipCode}` |

### 1.10 Princípios SOLID e boas práticas

| Princípio | Como aparece no código |
|-----------|-------------------------|
| **S** — Single Responsibility | Um handler por caso de uso; behaviors só validam |
| **O** — Open/Closed | Novos handlers/validators sem alterar os existentes |
| **L** — Liskov Substitution | Implementações de repositório e cache substituíveis |
| **I** — Interface Segregation | Repositórios e abstrações por agregado/serviço |
| **D** — Dependency Inversion | Domain define portas; Infra e API injetam implementações |
| **Separation of Concerns** | API sem MongoDB; Domain sem ASP.NET |

### 1.11 Regras de negócio principais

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

---

## 2. Versão e Bibliotecas

### Runtime

| Tecnologia | Versão |
|------------|--------|
| .NET / C# | 9.0 |
| ASP.NET Core | 9.0 |
| MongoDB | 7 |
| Redis | 7 |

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
| StackExchange.Redis | 2.8.16 | Cache distribuído (produtos e pedidos) |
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

| Serviço | Endereço / detalhe |
|---------|-------------------|
| API + Swagger | http://localhost:8080/swagger |
| MongoDB | `mongodb://localhost:27017` — base **`mongo-techsyslog`** |
| Redis | `localhost:6379` — prefixo de chaves **`redis-techsyslog:`** |

O Compose define apenas `ASPNETCORE_ENVIRONMENT=Development` no serviço `api`; Mongo, Redis e JWT vêm de `appsettings.Development.json`.

Parar e manter volumes:

```bash
docker compose down
```

Parar e remover volumes:

```bash
docker compose down -v
```

### Opção B — API local + MongoDB e Redis no Docker

1. Subir MongoDB e Redis:

```bash
docker compose up -d mongo redis --wait
```

2. Rodar a API (perfil `techsyslog-api` em `launchSettings.json`):

```bash
dotnet run --project techsyslog-api/techsyslog-api.csproj
```

| Recurso | URL |
|---------|-----|
| Swagger | http://localhost:5080/swagger |
| SignalR Hub | http://localhost:5080/hubs/notifications |

O `launchSettings.json` sobrescreve as connection strings para `localhost`, mantendo a base `mongo-techsyslog` e o prefixo Redis `redis-techsyslog:`.

### Configuração

A configuração fica nos arquivos JSON da API — **não** no `docker-compose.yml` (exceto `ASPNETCORE_ENVIRONMENT`).

| Arquivo | Uso |
|---------|-----|
| `appsettings.json` | Base e Production: hosts `localhost`, base `mongo-techsyslog`, prefixo `redis-techsyslog:` |
| `appsettings.Development.json` | Development: hosts `mongo` / `redis` (rede Docker), JWT, logging e coleções |
| `Properties/launchSettings.json` | `dotnet run`: força `Mongo__ConnectionString` e `Redis__ConnectionString` para `localhost` |

#### `appsettings.json` (base)

| Chave | Valor | Descrição |
|-------|-------|-----------|
| `Mongo:ConnectionString` | `mongodb://localhost:27017` | URI do MongoDB |
| `Mongo:DatabaseName` | `mongo-techsyslog` | Nome da base de dados |
| `Mongo:UsersCollection` | `users` | Coleção de usuários |
| `Mongo:OrdersCollection` | `orders` | Coleção de pedidos |
| `Mongo:ProductsCollection` | `products` | Coleção de produtos |
| `Mongo:NotificationsCollection` | `notifications` | Notificações |
| `Mongo:NotificationReadLogsCollection` | `notification_read_logs` | Leituras por usuário |
| `Redis:ConnectionString` | `localhost:6379` | Endereço do Redis |
| `Redis:InstanceName` | `redis-techsyslog:` | Prefixo das chaves no Redis |
| `Jwt:Secret` | *(arquivo)* | Chave de assinatura (mín. 32 caracteres) |
| `Jwt:Issuer` | `techsyslog-api` | Emissor do token |
| `Jwt:Audience` | `techsyslog-front` | Audiência |
| `Jwt:ExpirationHours` | `8` | Validade do JWT |

#### `appsettings.Development.json`

Mesmas chaves de Mongo, Redis e Jwt, com connection strings para a rede Docker:

| Chave | Valor (Development) |
|-------|---------------------|
| `Mongo:ConnectionString` | `mongodb://mongo:27017` |
| `Mongo:DatabaseName` | `mongo-techsyslog` |
| `Redis:ConnectionString` | `redis:6379` |
| `Redis:InstanceName` | `redis-techsyslog:` |

Inclui também `Logging` em nível `Debug` para a API.

#### `docker-compose.yml`

| Serviço | Imagem | Função |
|---------|--------|--------|
| `mongo` | `mongo:7` | Persistência; volume `mongo_data`; healthcheck com `mongosh` |
| `redis` | `redis:7-alpine` | Cache; healthcheck com `redis-cli ping` |
| `api` | build local | API na porta `8080`; `depends_on` com `service_healthy` |

Variável de ambiente do serviço `api`:

```yaml
environment:
  ASPNETCORE_ENVIRONMENT: Development
```

#### Sobrescrever via ambiente (opcional)

O ASP.NET Core aceita `__` no lugar de `:` (útil em CI ou secrets):

```bash
Jwt__Secret=Sua-Chave-Secreta-Com-Pelo-Menos-32-Caracteres
Mongo__ConnectionString=mongodb://localhost:27017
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
│   │   ├── ICacheService.cs
│   │   ├── ICepLookupService.cs
│   │   ├── IJwtTokenService.cs
│   │   ├── IPasswordHasher.cs
│   │   └── IRealTimeNotifier.cs
│   ├── Caching/
│   │   ├── CacheKeys.cs
│   │   └── CacheInvalidation.cs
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
│   ├── Redis/
│   │   ├── RedisCacheService.cs
│   │   └── RedisSettings.cs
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
│   ├── appsettings.Development.json
│   ├── Properties/
│   │   └── launchSettings.json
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

Persistência no MongoDB na base **`mongo-techsyslog`** (configurável em `Mongo:DatabaseName`). Coleções padrão: `users`, `orders`, `products`, `notifications`, `notification_read_logs`.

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

**Índices criados na inicialização** (na base `mongo-techsyslog`):

| Coleção | Índice | Campo(s) |
|---------|--------|----------|
| `users` | `email_unique` | `email` |
| `orders` | `order_number_unique` | `orderNumber` |
| `products` | `ean_unique` | `ean` |
| `notification_read_logs` | `user_notification_unique` | `userId` + `notificationId` |

> Se você migrou de uma instalação antiga com base `techsyslog`, exporte os dados ou recrie a base `mongo-techsyslog` (por exemplo com `docker compose down -v` em ambiente de desenvolvimento).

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

---

## 6. Cache Redis

O Redis acelera as leituras de **produtos** e **pedidos** sem alterar o contrato da API. Os dados continuam persistidos no MongoDB; o cache é uma camada de performance.

### Configuração

| Chave | Onde | Valor |
|-------|------|-------|
| `Redis:ConnectionString` | `appsettings.json` | `localhost:6379` |
| `Redis:ConnectionString` | `appsettings.Development.json` | `redis:6379` |
| `Redis:InstanceName` | ambos | `redis-techsyslog:` |
| `Mongo:DatabaseName` | ambos | `mongo-techsyslog` |

Com `docker compose up`, a API em Development usa `redis:6379` e `mongodb://mongo:27017` do `appsettings.Development.json`.

### TTL e escopo

| Item | Valor |
|------|--------|
| Tempo de expiração | **5 minutos** (`CacheKeys.DefaultExpiration`) |
| Queries em cache | `GetAllProducts`, `SearchProducts`, `GetProductById`, `GetAllOrders`, `SearchOrders`, `GetOrderById` |

Cada resposta cacheada é o envelope `Result<T>` serializado em JSON (camelCase).

### Chaves

| Padrão | Exemplo |
|--------|---------|
| `products:all` | Lista completa de produtos |
| `products:id:{guid}` | Produto por ID |
| `products:search:{termo}:{skip}:{take}` | Busca paginada |
| `orders:all` | Lista completa de pedidos |
| `orders:id:{guid}` | Pedido por ID |
| `orders:search:{termo}:{skip}:{take}` | Busca paginada |

No Redis, as chaves ficam prefixadas pelo `InstanceName`, por exemplo: `redis-techsyslog:products:all`.

### Invalidação

O cache é limpo por prefixo (`products:` ou `orders:`) após operações que alteram os dados:

| Operação | Prefixos invalidados |
|----------|----------------------|
| Criar / atualizar produto | `products:` |
| Criar / atualizar / cancelar pedido | `products:` e `orders:` (estoque) |
| Iniciar atendimento / registrar entrega | `orders:` |

Implementação: `ICacheService` (Application) → `RedisCacheService` (Infra), helpers em `CacheInvalidation`.

### Subir apenas o Redis (desenvolvimento local)

```bash
docker run -d -p 6379:6379 --name techsyslog-redis redis:7-alpine
```

Ou via Compose:

```bash
docker compose up -d redis --wait
```
