# TechsysLog — Frontend

SPA em **Angular 21** para operação logística: pedidos, produtos, entregas, dashboard e notificações em tempo real via **SignalR**.

**Angular 21** · **SignalR** · **Reactive Forms** · **JWT**

---

## Sumário

1. [Arquitetura e Organização](#1-arquitetura-e-organização)
2. [Versão e Bibliotecas](#2-versão-e-bibliotecas)
3. [Como Iniciar](#3-como-iniciar)
4. [Estrutura de Pastas](#4-estrutura-de-pastas)
5. [Integração com a API](#5-integração-com-a-api)

---

## 1. Arquitetura e Organização

### Visão geral

```
┌─────────────────────────────────────────────────────────┐
│  Pages (feature components)                             │
│  login · register · dashboard · pedidos · produtos ·  │
│  entregas · notificações                                │
├─────────────────────────────────────────────────────────┤
│  Layout (app-layout) — menu + área autenticada          │
├─────────────────────────────────────────────────────────┤
│  Core                                                   │
│  services · guards · interceptors · models · validators │
├─────────────────────────────────────────────────────────┤
│  Environments (apiUrl, hubUrl)                          │
└─────────────────────────────────────────────────────────┘
         │ HttpClient + JWT          │ SignalR (WebSocket)
         ▼                           ▼
    TechsysLog API              /hubs/notifications
```

### Padrões utilizados

| Padrão | Implementação |
|--------|----------------|
| **Standalone components** | Todos os componentes sem `NgModule` |
| **Lazy loading** | Rotas com `loadComponent` para code-splitting |
| **Feature folders** | `pages/orders`, `pages/products`, etc. |
| **Services por domínio** | `orders-api`, `products-api`, `auth-api`, `dashboard-api` |
| **Auth guard** | `authGuard` protege rotas internas |
| **HTTP interceptor** | Injeta `Authorization: Bearer` em todas as requisições |
| **Signals** | Estado local reativo (`signal`, `computed`) nos componentes |
| **Validação espelhada** | `whatsapp-phone.validator.ts` alinhado ao domínio backend |

### Fluxo de autenticação

1. Usuário faz login em `/login` → `AuthApiService` chama `POST /api/auth/login`.
2. Token JWT e dados do usuário ficam em `AuthService` (localStorage).
3. `authInterceptor` anexa o token nas requisições HTTP.
4. `SignalRService` conecta ao hub com `access_token` na query string.
5. Rotas protegidas redirecionam para `/login` se não autenticado.

### Fluxo de pedido (criação)

1. Busca produtos paginada (`GET /api/products/search`).
2. Monta carrinho com controle de estoque (`order-stock.util.ts`).
3. Consulta CEP (`GET /api/addresses/cep/{digits}`).
4. Valida nome, WhatsApp e endereço no formulário reativo.
5. Envia `POST /api/orders` com itens e endereço.
6. Lista de pedidos atualiza via SignalR (`orderCreated$`).

---

## 2. Versão e Bibliotecas

### Runtime

| Tecnologia | Versão |
|------------|--------|
| Node.js | 20+ recomendado |
| Angular | 21.1.x |
| TypeScript | 5.9.x |
| RxJS | 7.8.x |

### Dependências principais

| Pacote | Versão | Função |
|--------|--------|--------|
| `@angular/core` | ^21.1.0 | Framework |
| `@angular/router` | ^21.1.0 | Roteamento e lazy load |
| `@angular/forms` | ^21.1.0 | Reactive Forms |
| `@angular/common` | ^21.1.0 | Pipes, HTTP |
| `@microsoft/signalr` | ^10.0.0 | Hub de notificações |
| `rxjs` | ~7.8.0 | Programação reativa |

### DevDependencies

| Pacote | Função |
|--------|--------|
| `@angular/cli` | CLI e build |
| `@angular/build` | Application builder (esbuild) |
| `vitest` | Testes unitários (configurado no projeto) |

---

## 3. Como Iniciar

### Pré-requisitos

- Node.js 20+
- API backend rodando (ver [README do backend](../techsyslog-back/README.md)) — MongoDB (`mongo-techsyslog`) e Redis (`redis-techsyslog:`) conforme a opção escolhida (Docker ou local)

### Instalação e execução

```bash
cd techsyslog-front
npm install
npm start
```

| Recurso | URL |
|---------|-----|
| Aplicação | http://localhost:4200 |
| Login | http://localhost:4200/login |
| Cadastro | http://localhost:4200/register |

### Build de produção

```bash
npm run build
```

Saída em `dist/techsyslog-front/`.

### Configuração (`src/environments/environment.ts`)

| Chave | Padrão (dev) | Descrição |
|-------|----------------|-----------|
| `apiUrl` | `http://localhost:5080/api` | Base da API REST |
| `hubUrl` | `http://localhost:5080/hubs/notifications` | URL do SignalR Hub |

Para API no Docker (porta 8080), ajuste:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:8080/api',
  hubUrl: 'http://localhost:8080/hubs/notifications',
};
```

### Primeiro uso

1. Cadastre um usuário em `/register`.
2. Faça login em `/login`.
3. Acesse `/inicio` (dashboard), `/pedidos`, `/produtos` e `/entregas`.

---

## 4. Estrutura de Pastas

```
techsyslog-front/
│
├── src/
│   ├── app/
│   │   ├── core/
│   │   │   ├── guards/
│   │   │   │   └── auth.guard.ts              # Proteção de rotas autenticadas
│   │   │   ├── interceptors/
│   │   │   │   └── auth.interceptor.ts        # Header Authorization
│   │   │   ├── models/
│   │   │   │   └── app.models.ts              # Order, Product, ApiResult, etc.
│   │   │   ├── services/
│   │   │   │   ├── auth-api.service.ts
│   │   │   │   ├── auth.service.ts            # Sessão JWT no localStorage
│   │   │   │   ├── orders-api.service.ts
│   │   │   │   ├── products-api.service.ts
│   │   │   │   ├── dashboard-api.service.ts
│   │   │   │   ├── signalr.service.ts         # Conexão e eventos em tempo real
│   │   │   │   └── notification-store.service.ts
│   │   │   └── validators/
│   │   │       └── whatsapp-phone.validator.ts
│   │   │
│   │   ├── layout/
│   │   │   └── app-layout.component.*         # Shell com navegação
│   │   │
│   │   ├── pages/
│   │   │   ├── login/
│   │   │   ├── register/
│   │   │   ├── dashboard/
│   │   │   ├── orders/
│   │   │   │   ├── order-list/
│   │   │   │   ├── order-create/
│   │   │   │   ├── order-edit/
│   │   │   │   └── order-stock.util.ts        # Regras de estoque no carrinho
│   │   │   ├── products/
│   │   │   │   ├── product-list/
│   │   │   │   └── product-form/
│   │   │   ├── deliveries/
│   │   │   │   └── delivery-register/
│   │   │   └── notifications/
│   │   │       └── notification-list/
│   │   │
│   │   ├── shared/styles/
│   │   │   └── page.scss                      # Estilos compartilhados de página
│   │   ├── app.routes.ts
│   │   ├── app.config.ts
│   │   └── app.ts
│   │
│   ├── environments/
│   │   └── environment.ts
│   ├── index.html
│   └── styles.scss
│
├── angular.json
├── package.json
└── tsconfig.json
```

### Rotas principais

| Rota | Componente | Auth |
|------|------------|------|
| `/login` | Login | Não |
| `/register` | Register | Não |
| `/inicio` | Dashboard | Sim |
| `/pedidos` | Lista de pedidos | Sim |
| `/pedidos/novo` | Novo pedido | Sim |
| `/pedidos/:id/editar` | Editar pedido | Sim |
| `/produtos` | Lista de produtos | Sim |
| `/produtos/novo` | Novo produto | Sim |
| `/produtos/:id` | Editar produto | Sim |
| `/entregas` | Registrar entrega | Sim |
| `/notificacoes` | Notificações | Sim |

---

## 5. Integração com a API

### Arquitetura do backend (contrato)

A API segue **Clean Architecture + CQRS + DDD** (MediatR, `Result<T>`, cache Redis). O front não conhece entidades de domínio — apenas DTOs JSON.

| Conceito backend | No frontend (`app.models.ts`) |
|------------------|-------------------------------|
| `Result<T>` | `ApiResult<T>` (`success`, `message`, `data`) |
| `OrderResponseDto` | `Order`, `OrderItem` |
| `ProductResponseDto` | `Product` |
| SignalR `OrderCreated` / `DeliveryRegistered` | `SignalRService` + atualização de listas |

Documentação completa da API (camadas, design patterns, modelos): [techsyslog-back/README.md — Arquitetura da API](../techsyslog-back/README.md#1-arquitetura-da-api).

### Serviços HTTP

| Serviço | Responsabilidade |
|---------|------------------|
| `AuthApiService` | `POST /auth/register`, `POST /auth/login` |
| `OrdersApiService` | CRUD pedidos, entregas, CEP, notificações HTTP |
| `ProductsApiService` | CRUD e busca de produtos |
| `DashboardApiService` | `GET /dashboard/summary` |

### Endpoints consumidos pelo frontend

| Operação | Método | Rota (relativa a `apiUrl`) |
|----------|--------|----------------------------|
| Login | POST | `/auth/login` |
| Cadastro | POST | `/auth/register` |
| Resumo dashboard | GET | `/dashboard/summary` |
| Listar pedidos | GET | `/orders` |
| Buscar pedidos | GET | `/orders/search` |
| Pedido por ID | GET | `/orders/{id}` |
| Criar pedido | POST | `/orders` |
| Atualizar pedido | PUT | `/orders/{id}` |
| Iniciar atendimento | POST | `/orders/{id}/start-attendance` |
| Cancelar pedido | POST | `/orders/{id}/cancel` |
| Registrar entrega | POST | `/orders/deliveries` |
| Pedidos para entrega | GET | `/orders/delivery-select` |
| Consultar CEP | GET | `/addresses/cep/{digits}` |
| Listar produtos | GET | `/products` |
| Buscar produtos | GET | `/products/search` |
| Criar/atualizar produto | POST/PUT | `/products`, `/products/{id}` |
| Notificações | GET | `/notifications` |
| Marcar lida | POST | `/notifications/{id}/read` |

### Payload de criação de pedido

```json
{
  "customerName": "Maria Silva",
  "whatsAppPhone": "(11) 99999-9999",
  "description": "Pedido mensal",
  "deliveryAddress": {
    "zipCode": "01310-100",
    "street": "Avenida Paulista",
    "number": "1000",
    "neighborhood": "Bela Vista",
    "city": "São Paulo",
    "state": "SP"
  },
  "items": [
    { "productId": "guid", "quantity": 2 }
  ]
}
```

### SignalR — eventos escutados

| Evento (hub) | Uso no front |
|--------------|--------------|
| `OrderCreated` | Atualiza lista de pedidos e notificações |
| `DeliveryRegistered` | Atualiza status do pedido na lista |

Conexão iniciada após login em `SignalRService`; token enviado como `access_token` na URL do hub.

### Modelo `Order` (TypeScript)

```typescript
interface Order {
  id: string;
  orderNumber: string;
  customerName: string;
  whatsAppPhone: string;
  whatsAppPhoneFormatted: string;
  description: string;
  value: number;
  deliveryAddress: DeliveryAddress;
  items: OrderItem[];
  status: 'Pending' | 'InAttendance' | 'Finished' | 'Cancelled';
  finishedAtUtc: string | null;
  createdByUserId: string;
  createdAtUtc: string;
  updatedAtUtc: string;
}
```

Todas as respostas da API seguem:

```typescript
interface ApiResult<T> {
  success: boolean;
  message: string;
  data: T | null;
}
```
