# 🛒 Distributed E-Shop  
**A Microservice-based E-Commerce System built with .NET 8, DDD, and Blazor**

---

## 📖 Overview
Distributed E-Shop är ett utbildnings- och praktikprojekt byggt under LIA-perioden hos **Xlent**.  
Systemet visar hur man implementerar en **distribuerad e-handelslösning** med:

- 🧱 **Microservices** (Identity, Product, Order, Stock, Notification)
- 🧭 **Domain-Driven Design (DDD)**
- 🔐 **JWT-baserad autentisering**
- 🧩 **YARP Gateway**
- 💬 **SignalR-notifieringar**
- 🧑‍💻 **Blazor WebAssembly-klient**

Målet var att skapa en realistisk arkitektur där varje tjänst är självständig, tydligt ansvarsfördelad och kommunicerar över HTTP.

---

## 🧱 Architecture Overview

```
 ┌────────────────────────────────────────────┐
 │                Blazor Client               │
 │ (Login, Products, Cart, Orders, etc.)      │
 └────────────────────────────────────────────┘
                     │
                     ▼
          ┌──────────────────────┐
          │     YARP Gateway     │
          │ Routes requests to   │
          │ internal services    │
          └──────────────────────┘
                     │
     ┌───────────────┼──────────────────────┐
     ▼               ▼                      ▼
┌──────────┐   ┌────────────┐       ┌────────────────┐
│Identity  │   │Product/Stock│       │Order Service   │
│Service   │   │Services     │       │(DDD Aggregate) │
│(JWT Auth)│   │(DDD + EF)   │       │Manages Orders  │
└──────────┘   └────────────┘       └────────────────┘
                     │
                     ▼
           ┌────────────────────┐
           │ NotificationService│
           │ (SignalR Real-Time)│
           └────────────────────┘
```

---

## ⚙️ Setup Instructions

### 🧩 Prerequisites
- .NET 8 SDK  
- SQL Server (LocalDB eller Docker)  
- Visual Studio / VS Code  
- (Valfritt) Postman för testning  

---

### 🧱 Start Services

1. **IdentityService**  
   ```bash
   cd src/IdentityService
   dotnet run
   ```
   → http://localhost:4001  
   Hanterar registrering, inloggning och JWT-utgivning.

2. **ProductService**  
   ```bash
   cd src/ProductService
   dotnet run
   ```
   → http://localhost:4004  
   Hanterar produkter och kategorier.

3. **OrderService**  
   ```bash
   cd src/OrderService
   dotnet run
   ```
   → http://localhost:4003  
   Skapar och uppdaterar ordrar.

4. **StockService**  
   ```bash
   cd src/StockService
   dotnet run
   ```
   → http://localhost:4005  
   Hanterar lager och kvantitet.

5. **NotificationService**  
   ```bash
   cd src/NotificationService
   dotnet run
   ```
   → http://localhost:4002  
   Hanterar realtidsnotifieringar (SignalR).

6. **Gateway (YARP)**  
   ```bash
   cd src/Gateway
   dotnet run
   ```
   → http://localhost:7000  
   All trafik från klienten går via denna gateway.

7. **Blazor Client**  
   ```bash
   cd src/BlazorClient
   dotnet run
   ```
   → http://localhost:5000  
   WebApp för kund och administratör.

---

## 🔐 Authentication Flow

**Login**
```http
POST http://localhost:4001/api/auth/login
Content-Type: application/json

{
  "email": "kund@gmail.com",
  "password": "Test123!"
}
```

**Response**
```json
{
  "token": "<jwt-token>"
}
```

**Include Token**
```http
Authorization: Bearer <jwt-token>
```

**JWT Example**
```json
{
  "sub": "X0GN-33WM",
  "email": "kund@gmail.com",
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role": [
    "Customer",
    "Admin"
  ],
  "iss": "IdentityService",
  "aud": "client"
}
```

---

## 🧩 API Endpoints Summary

### 🔑 IdentityService (http://localhost:4001)
| Method | Endpoint | Description |
|--------|-----------|-------------|
| `POST` | `/api/auth/login` | Log in and receive JWT |
| `POST` | `/api/auth/register` | Register new user |
| `PUT`  | `/api/auth/{customerId}` | Update user info |
| `GET`  | `/api/auth/me` | Get current user profile |

---

### 🏷️ ProductService (http://localhost:4004)

**Category**
| Method | Endpoint | Description |
|--------|-----------|-------------|
| `GET`  | `/api/categories` | Get all categories |
| `POST` | `/api/categories` | Create new category |
| `GET`  | `/api/categories/{prefix}` | Get category by prefix |
| `PUT`  | `/api/categories/{prefix}` | Update category |

**Product**
| Method | Endpoint | Description |
|--------|-----------|-------------|
| `GET`  | `/api/products` | Get all products |
| `POST` | `/api/products` | Create new product |
| `GET`  | `/api/products/{articleNumber}` | Get product by article number |
| `PUT`  | `/api/products/{articleNumber}` | Update product |
| `POST` | `/api/products/pricesfororder` | Fetch prices for order |

---

### 📦 StockService (http://localhost:4005)
| Method | Endpoint | Description |
|--------|-----------|-------------|
| `GET`  | `/api/Stock` | Get all stock items |
| `POST` | `/api/Stock` | Create stock item |
| `POST` | `/api/Stock/selected` | Get selected stock items |
| `PATCH`| `/api/Stock/{articleNumber}/increase` | Increase quantity |
| `PATCH`| `/api/Stock/{articleNumber}/decrease` | Decrease quantity |
| `PUT`  | `/api/Stock/decrease` | Update stock quantity |

---

### 📦 OrderService (http://localhost:4003)
| Method | Endpoint | Description |
|--------|-----------|-------------|
| `GET`  | `/api/orders` | Get all orders |
| `GET`  | `/api/orders/{orderNumber}` | Get order by number |
| `GET`  | `/api/orders/customer/{userId}` | Get orders by customer |
| `POST` | `/api/orders` | Create new order |
| `PATCH`| `/api/orders/{orderNumber}/status` | Update order status |

---

### 🔔 NotificationService (http://localhost:4002)
| Method | Endpoint | Description |
|--------|-----------|-------------|
| `POST` | `/api/notifications` | Send or broadcast notification |

---

## 🧠 Domain-Driven Design Summary

| Concept | Example | Description |
|----------|----------|-------------|
| **Entity** | `Order`, `Product`, `Stock` | Has unique identity |
| **Value Object** | `ArticleNumber`, `Quantity`, `Money` | Immutable, equality by value |
| **Aggregate Root** | `Order` | Controls consistency of its rows |
| **Repository** | `IOrderRepository` | Abstract persistence |
| **AppService** | `OrderAppService` | Orchestrates domain + repo |
| **DTOs** | `CreateOrderDto`, `StockDto` | Map between API and domain |

---

## 📊 Logging & Tracing

- Each request includes headers:
  - `X-GatewayRequestID`
  - `X-SessionID`
  - `X-RequestId`
- Logged via **Serilog** to console & file
- Compatible with **OpenTelemetry** for future distributed tracing

Example log:
```
[INF] (Sess:a7226a37-aa8a-4748-8ddf-25feb35cf141 User:"X0GN-33WM")
Order created successfully - OrderNumber: ORD-202510301259-A17C31
```

---

## 🧰 Tech Stack

| Layer | Stack |
|--------|-------|
| Frontend | Blazor WebAssembly + Blazorise |
| Gateway | YARP Reverse Proxy |
| Services | ASP.NET Core Web API (DDD + EF Core) |
| Auth | ASP.NET Identity + JWT |
| Realtime | SignalR |
| Database | SQL Server |
| Logging | Serilog (+ OpenTelemetry-ready) |

---

## 🧭 Example Flow: Create Order

1. **Customer logs in** → receives JWT  
2. **Client** calls Gateway:  
   ```
   POST /api/orders
   Authorization: Bearer <token>
   ```
3. **Gateway** routes → OrderService  
4. **OrderService** validates + calls:
   - `ProductService` for product validation
   - `StockService` for stock check  
5. If all OK → Order created  
6. **NotificationService** sends SignalR event → Blazor client updates UI

---

## ✅ Next Steps / Improvements

- Introduce async communication (RabbitMQ or Azure Service Bus)  
- Add centralized OpenTelemetry tracing  
- Containerize all services (Docker Compose)  
- Integration testing between services  
- CI/CD to Azure Container Apps  

---

## 👨‍💻 Authors

**Robert & Conny**  
*LIA Student @ Xlent (2025)*  
Focus areas: Microservices, DDD, Blazor, and Secure Architecture.

---

## 🪪 License
MIT License – Free to use for educational purposes.
