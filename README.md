# TechsysLog

Sistema de controle de pedidos, produtos e entregas para operações logísticas, com notificações em tempo real para a equipe.

**Backend:** .NET 9 · MongoDB · Redis · JWT · SignalR  
**Frontend:** Angular 21 · SignalR Client

---

## Sumário

- [Visão do projeto](#visão-do-projeto)
- [Arquitetura geral](#arquitetura-geral)
- [Repositórios](#repositórios)
- [Como executar o sistema completo](#como-executar-o-sistema-completo)
- [Documentação detalhada](#documentação-detalhada)

---

## Visão do projeto

O **TechsysLog** permite que usuários autenticados:

- Cadastrem e gerenciem **produtos** (EAN, estoque, status).
- Criem **pedidos** com cliente, WhatsApp, itens, endereço de entrega (CEP via ViaCEP) e controle de estoque.
- Acompanhem o ciclo do pedido: pendente → em atendimento → entregue ou cancelado.
- Registrem **entregas** vinculadas ao número do pedido.
- Recebam **notificações em tempo real** (novo pedido, entrega registrada) via SignalR.
- Visualizem um **dashboard** com totais de pedidos e notificações não lidas.

---

## Arquitetura geral

```
┌──────────────────────────────────────────────────────────────────┐
│                     techsyslog-front                             │
│         Angular 21 · feature folders · HttpClient · SignalR      │
└────────────────────────────┬─────────────────────────────────────┘
                             │ REST (JSON) + WebSocket
                             │ JWT Bearer / access_token (hub)
                             ▼
┌──────────────────────────────────────────────────────────────────┐
│                     techsyslog-back (API)                        │
│  ┌─────────┐    MediatR     ┌──────────────┐    ┌──────────┐   │
│  │   API   │ ─────────────► │ Application  │ ─► │  Domain  │   │
│  │Controllers│              │ CQRS Handlers│    │ Entities │   │
│  │  Hubs   │ ◄───────────── │ DTOs · Cache │ ◄─ │   VOs    │   │
│  └─────────┘                └──────┬───────┘    └────┬─────┘   │
│                                    │                  │         │
│                           ┌────────▼──────────────────▼─────┐   │
│                           │      Infrastructure            │   │
│                           │ Mongo · Redis · JWT · ViaCEP   │   │
│                           └────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────────┘
```

### Arquitetura da API (backend)

A API é organizada em **Clean Architecture** com quatro projetos .NET. Detalhes completos (fluxo, modelos, design patterns): [techsyslog-back/README.md — seção 1](techsyslog-back/README.md#1-arquitetura-da-api).

| Camada | Projeto | Papel |
|--------|---------|-------|
| **API** | `techsyslog-api` | Adaptadores HTTP e SignalR; delega ao MediatR |
| **Application** | `techsyslog-application` | CQRS: commands, queries, handlers, validators, DTOs |
| **Domain** | `techsyslog-domain` | Entidades, value objects, regras, `Result<T>`, contratos |
| **Infrastructure** | `techsyslog-infra` | MongoDB, Redis, JWT, BCrypt, ViaCEP |

### Padrões arquiteturais

| Padrão | Uso |
|--------|-----|
| **Clean Architecture** | Dependência para dentro; domínio sem ASP.NET/Mongo |
| **CQRS** | Commands (escrita) e queries (leitura) via MediatR |
| **DDD tático** | Aggregate `Order`, VOs (`DeliveryAddress`, `WhatsAppPhone`), repositories |
| **Ports & Adapters** | `I*Repository`, `ICacheService`, `ICepLookupService` |
| **Cache-aside** | Redis nas leituras de produtos e pedidos (TTL 5 min) |

### Design patterns (resumo)

| Pattern | Onde |
|---------|------|
| Mediator | MediatR — controller → handler |
| Pipeline / Chain of Responsibility | `ValidationBehavior` + FluentValidation |
| Repository | Interfaces no Domain; `*MongoRepository` na Infra |
| Result envelope | `Result<T>` em todas as respostas da API |
| DTO + Mapper | `*ResponseDto`, `EntityMapper`, `DocumentMapper` |
| Factory Method | `Order.Create`, `Product.Create`, VOs |
| Adapter | `ViaCepLookupService`, `SignalRRealTimeNotifier` |

### Modelos (visão rápida)

| Camada | Tipos principais |
|--------|------------------|
| **Domain** | `Order`, `Product`, `User`, `Notification`; VOs; `I*Repository` |
| **Application** | `*Command`, `*Query`, `*Handler`, `*Request`, `*ResponseDto` |
| **Infrastructure** | `*Document` (MongoDB), `*MongoRepository`, `RedisCacheService` |
| **API** | Controllers, `NotificationsHub`, middleware |

O frontend consome apenas JSON (`Result<T>`) e o hub SignalR — não acessa entidades de domínio nem MongoDB diretamente.

### Comunicação entre front e back

| Canal | Protocolo | Autenticação |
|-------|-----------|--------------|
| REST | HTTP/JSON | Header `Authorization: Bearer {jwt}` |
| Tempo real | SignalR WebSocket | Query `access_token={jwt}` |

Envelope padrão das respostas:

```json
{
  "success": true,
  "message": "Operation completed successfully.",
  "data": { }
}
```

### Decisões técnicas

| Tópico | Decisão |
|--------|---------|
| Arquitetura backend | Clean Architecture + CQRS + DDD tático + MediatR |
| Design patterns | Mediator, Repository, Result, DTO, Pipeline, Cache-aside, Adapter |
| Base MongoDB | `mongo-techsyslog` |
| Cache de leitura | Redis 7 — prefixo `redis-techsyslog:`, produtos e pedidos, TTL 5 min |
| Configuração | `appsettings.json` + `appsettings.Development.json`; Compose só define `Development` |
| Status do pedido | `Pending`, `InAttendance`, `Finished`, `Cancelled` |
| Notificações | Broadcast via SignalR para clientes conectados |
| Leitura de notificação | Coleção `notification_read_logs` com par único `(userId, notificationId)` |
| CEP | `GET /api/addresses/cep/{zipCode}` integrado ao ViaCEP |
| WhatsApp | Value Object com validação de celular BR; armazenamento canônico com DDI 55 |
| Senha | Hash BCrypt — nunca persistida em texto plano |
| Estoque | Decrementado na criação do pedido; ajustado na edição |

---

## Repositórios

```
techsyslog/
├── techsyslog-back/     → API, domínio, infraestrutura e testes (.NET 9)
├── techsyslog-front/    → SPA Angular 21
└── README.md            → este arquivo (visão geral)
```

---

## Como executar o sistema completo

### Pré-requisitos

- .NET SDK 9.0+
- Node.js 20+
- Docker (opcional, para MongoDB, Redis e API containerizada)

### Passo 1 — Backend

**Docker (API + MongoDB + Redis):**

```bash
cd techsyslog-back
docker compose up --build
```

→ Swagger: http://localhost:8080/swagger  
→ MongoDB: base `mongo-techsyslog` em `localhost:27017` · Redis: `localhost:6379` (prefixo `redis-techsyslog:`)

A API no container lê `appsettings.Development.json` (`mongodb://mongo:27017`, `redis:6379`). O Compose não repete variáveis de conexão.

**Local (MongoDB e Redis no Docker, API com `dotnet run`):**

```bash
cd techsyslog-back
docker compose up -d mongo redis --wait
dotnet run --project techsyslog-api/techsyslog-api.csproj
```

→ Swagger: http://localhost:5080/swagger  

O `launchSettings.json` aponta Mongo e Redis para `localhost`, usando a mesma base e o mesmo prefixo de cache.

### Passo 2 — Frontend

```bash
cd techsyslog-front
npm install
npm start
```

→ App: http://localhost:4200

Confirme que `src/environments/environment.ts` aponta para a mesma porta da API (`5080` local ou `8080` Docker).

### Passo 3 — Uso

1. Cadastre um usuário em http://localhost:4200/register  
2. Faça login em http://localhost:4200/login  
3. Use o menu: início, pedidos, produtos, entregas e notificações  

### Testes do backend

```bash
cd techsyslog-back
dotnet test techsyslog.sln -c Release
```

---

## Documentação detalhada

Documentação completa no estilo do projeto de referência (camadas, pacotes, endpoints, modelagem):

| Documento | Conteúdo |
|-----------|----------|
| [techsyslog-back/README.md](techsyslog-back/README.md) | Arquitetura da API, padrões, design patterns, modelos, Docker, endpoints, MongoDB, Redis |
| [techsyslog-front/README.md](techsyslog-front/README.md) | Arquitetura frontend, rotas, serviços, SignalR, integração com a API |

---

## Stack resumida

| Área | Tecnologias |
|------|-------------|
| **Backend** | ASP.NET Core 9, MediatR, FluentValidation, MongoDB.Driver, StackExchange.Redis, JWT, SignalR, ViaCEP, BCrypt, xUnit |
| **Frontend** | Angular 21, RxJS, Reactive Forms, @microsoft/signalr, HttpClient |
| **Infra** | MongoDB 7, Redis 7, Docker Compose |
