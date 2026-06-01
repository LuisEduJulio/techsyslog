# TechsysLog

Sistema de controle de pedidos, produtos e entregas para operações logísticas, com notificações em tempo real para a equipe.

**Backend:** .NET 9 · MongoDB · JWT · SignalR  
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
│              Angular 21 · HttpClient · SignalR                     │
│   Pages: dashboard · pedidos · produtos · entregas · notificações│
└────────────────────────────┬─────────────────────────────────────┘
                             │ REST (JSON) + WebSocket
                             │ JWT Bearer / access_token (hub)
                             ▼
┌──────────────────────────────────────────────────────────────────┐
│                     techsyslog-back                              │
│         ASP.NET Core 9 · MediatR · FluentValidation              │
│  ┌─────────┐  ┌──────────────┐  ┌────────┐  ┌───────────────┐   │
│  │   API   │→ │ Application  │→ │ Domain │← │ Infrastructure│   │
│  └─────────┘  └──────────────┘  └────────┘  └───────┬───────┘   │
│       │ SignalR Hub                                  │           │
└───────┼──────────────────────────────────────────────┼───────────┘
        │                                              │
        │                              ┌───────────────┴────────────┐
        │                              │ MongoDB 7                  │
        │                              │ users · orders · products  │
        │                              │ notifications · read_logs  │
        │                              └────────────────────────────┘
        │                              ┌────────────────────────────┐
        └──────────────────────────────│ ViaCEP (HTTP externo)      │
                                       └────────────────────────────┘
```

### Camadas do backend (Clean Architecture)

| Camada | Projeto | Papel |
|--------|---------|-------|
| API | `techsyslog-api` | HTTP, Swagger, JWT, SignalR Hub, middleware |
| Application | `techsyslog-application` | CQRS (MediatR), validação, DTOs, mapeamentos |
| Domain | `techsyslog-domain` | Entidades, value objects, regras, contratos de repositório |
| Infrastructure | `techsyslog-infra` | MongoDB, BCrypt, JWT, ViaCEP, notificador SignalR |

O frontend consome apenas a API e o hub — não acessa banco nem regras de domínio diretamente.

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
| Arquitetura backend | Clean Architecture + CQRS (MediatR) + MongoDB |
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
- Docker (opcional, para MongoDB e API containerizada)

### Passo 1 — Backend

**Docker (API + MongoDB):**

```bash
cd techsyslog-back
docker compose up --build
```

→ Swagger: http://localhost:8080/swagger

**Local (MongoDB no Docker, API com `dotnet run`):**

```bash
cd techsyslog-back
docker compose up -d mongo --wait
dotnet run --project techsyslog-api/techsyslog-api.csproj
```

→ Swagger: http://localhost:5080/swagger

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
| [techsyslog-back/README.md](techsyslog-back/README.md) | Arquitetura backend, bibliotecas, Docker, configuração, endpoints, pastas, MongoDB |
| [techsyslog-front/README.md](techsyslog-front/README.md) | Arquitetura frontend, rotas, serviços, SignalR, integração com a API |

---

## Stack resumida

| Área | Tecnologias |
|------|-------------|
| **Backend** | ASP.NET Core 9, MediatR, FluentValidation, MongoDB.Driver, JWT, SignalR, ViaCEP, BCrypt, xUnit |
| **Frontend** | Angular 21, RxJS, Reactive Forms, @microsoft/signalr, HttpClient |
| **Infra** | MongoDB 7, Docker Compose |
