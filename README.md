# Order Management System

A production-ready microservices solution built with **.NET 8**, implementing **Clean Architecture**, **CQRS**, **Domain-Driven Design (DDD)**, and **asynchronous event-driven messaging** via RabbitMQ.

---

## Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Services](#services)
- [Messaging Events](#messaging-events)
- [Getting Started](#getting-started)
- [API Reference](#api-reference)
- [Configuration](#configuration)
- [Development Commands](#development-commands)
- [Troubleshooting](#troubleshooting)

---

## Overview

The system consists of three independent microservices that communicate asynchronously through RabbitMQ, all exposed through a single API Gateway:

| Service | Responsibility | Port |
|---|---|---|
| Orders API | Order creation, confirmation, and lifecycle management | 5001 |
| Inventory API | Stock management and inventory reservation | 5002 |
| Shipping API | Shipment creation, dispatch, and delivery tracking | 5003 |
| API Gateway | Single entry point, request routing via Ocelot | 7000 |

---

## Architecture

### Clean Architecture Layers

Each microservice follows Clean Architecture with strict dependency rules:

```
Domain Layer          → Entities, Aggregates, Domain Events (no dependencies)
Application Layer     → Commands, Queries, Handlers, Repository Interfaces
Infrastructure Layer  → EF Core DbContext, Repository Implementations, Messaging
API Layer             → Controllers, DTOs, Swagger, DI Composition Root
```

### CQRS Pattern

All write operations use **Commands** and all read operations use **Queries**, dispatched via MediatR:

```csharp
// Command (write)
public record CreateOrderCommand(
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    List<CreateOrderLineItemDto> LineItems) : IRequest<CreateOrderResponse>;

// Query (read)
public record GetOrderQuery(Guid OrderId) : IRequest<GetOrderResponse>;
```

### Domain-Driven Design

Aggregates encapsulate business logic and raise domain events:

```csharp
public abstract class AggregateRoot : Entity
{
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
```

### Validation Pipeline

All commands are automatically validated via a MediatR pipeline behavior before reaching handlers:

```csharp
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
```

---

## Technology Stack

| Category | Technology |
|---|---|
| Framework | .NET 8 |
| CQRS / Mediator | MediatR 12 |
| Validation | FluentValidation 11 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server 2022 |
| Messaging | MassTransit 8 + RabbitMQ 3.12 |
| API Gateway | Ocelot 21 |
| Logging | Serilog |
| Mapping | AutoMapper 13 |
| Containerization | Docker & Docker Compose |

---

## Project Structure

```
OrderManagement/
├── src/
│   ├── ApiGateway/
│   │   ├── Program.cs                        ← Ocelot + CORS setup
│   │   └── ocelot.json                       ← Route configuration
│   │
│   ├── BuildingBlocks/
│   │   ├── BuildingBlocks.Domain/
│   │   │   └── Entity.cs                     ← Entity, AggregateRoot, IDomainEvent
│   │   ├── BuildingBlocks.Application/
│   │   │   └── ValidationBehavior.cs         ← MediatR validation pipeline
│   │   └── BuildingBlocks.Messaging/
│   │       ├── Messages.cs                   ← Shared event contracts
│   │       └── MassTransitExtensions.cs      ← RabbitMQ configuration helper
│   │
│   └── Services/
│       ├── Orders/
│       │   ├── Orders.Domain/
│       │   │   └── Order.cs                  ← Order aggregate, OrderLineItem, OrderStatus
│       │   ├── Orders.Application/
│       │   │   ├── Features/
│       │   │   │   ├── CreateOrder/          ← CreateOrderCommand + Handler
│       │   │   │   ├── GetOrder/             ← GetOrderQuery + Handler
│       │   │   │   └── ConfirmOrder/         ← ConfirmOrderCommand + Handler
│       │   │   └── IOrderRepository.cs
│       │   ├── Orders.Infrastructure/
│       │   │   ├── Persistence/              ← OrdersDbContext, OrderRepository
│       │   │   └── DependencyInjection.cs
│       │   └── Orders.API/
│       │       └── Controllers/OrdersController.cs
│       │
│       ├── Inventory/
│       │   ├── Inventory.Domain/
│       │   │   └── InventoryItem.cs          ← InventoryItem aggregate
│       │   ├── Inventory.Application/
│       │   │   ├── Features/
│       │   │   │   ├── ReserveInventory/     ← ReserveInventoryCommand + Handler
│       │   │   │   └── GetInventory/         ← GetInventoryQuery + Handler
│       │   │   └── IInventoryRepository.cs
│       │   ├── Inventory.Infrastructure/
│       │   │   ├── Persistence/              ← InventoryDbContext, InventoryRepository
│       │   │   └── DependencyInjection.cs
│       │   └── Inventory.API/
│       │       └── Controllers/InventoryController.cs
│       │
│       └── Shipping/
│           ├── Shipping.Domain/
│           │   └── Shipment.cs               ← Shipment aggregate, ShipmentStatus
│           ├── Shipping.Application/
│           │   ├── Features/
│           │   │   ├── CreateShipment/       ← CreateShipmentCommand + Handler
│           │   │   ├── GetShipment/          ← GetShipmentQuery + Handler
│           │   │   └── DispatchShipment/     ← DispatchShipmentCommand + Handler
│           │   └── IShipmentRepository.cs
│           ├── Shipping.Infrastructure/
│           │   ├── Persistence/              ← ShippingDbContext, ShipmentRepository
│           │   └── DependencyInjection.cs
│           └── Shipping.API/
│               └── Controllers/ShipmentsController.cs
│
├── tests/
│   ├── Orders.UnitTests/                     ← Domain logic unit tests
│   ├── Orders.IntegrationTests/              ← Database & service integration tests
│   └── Orders.ArchitectureTests/             ← Clean Architecture rule enforcement
│
├── docker-compose.yml
├── .dockerignore
├── .gitignore
└── OrderManagement.sln
```

---

## Services

### Orders Service

Manages the full order lifecycle.

**Domain — `Order` Aggregate:**
- Statuses: `Pending → Confirmed → Shipping → Completed / Cancelled`
- Methods: `Create()`, `AddLineItem()`, `Confirm()`, `InitiateShipping()`, `Complete()`
- Automatically recalculates `TotalAmount` when line items are added

**Operations:**
- Create an order with customer details and line items
- Retrieve order details including all line items
- Confirm a pending order

---

### Inventory Service

Manages stock levels and reservations.

**Domain — `InventoryItem` Aggregate:**
- Tracks `QuantityOnHand`, `QuantityReserved`, and `ReorderLevel`
- `AvailableQuantity = QuantityOnHand - QuantityReserved`
- Methods: `Reserve()`, `Release()`, `AddStock()`
- Throws `InvalidOperationException` if reservation exceeds available stock

**Operations:**
- Reserve inventory for an order (returns `IsReserved: true/false`)
- Get current stock levels by SKU

---

### Shipping Service

Manages shipment creation and dispatch.

**Domain — `Shipment` Aggregate:**
- Statuses: `Pending → Dispatched → Delivered / Cancelled`
- Methods: `Create()`, `AddItem()`, `Dispatch(trackingNumber)`, `Deliver()`
- Records `DispatchedAt` and `DeliveredAt` timestamps

**Operations:**
- Create a shipment linked to an order
- Retrieve shipment details and tracking info
- Dispatch a shipment with a tracking number

---

## Messaging Events

Services communicate asynchronously via RabbitMQ. All event contracts are defined in `BuildingBlocks.Messaging`:

| Event | Publisher | Description |
|---|---|---|
| `OrderCreatedEvent` | Orders | Fired when a new order is placed |
| `OrderConfirmedEvent` | Orders | Fired when an order is confirmed |
| `OrderShippingInitiatedEvent` | Orders | Fired when shipping begins |
| `OrderCompletedEvent` | Orders | Fired when an order is completed |
| `InventoryReservedEvent` | Inventory | Fired on successful reservation |
| `InventoryReservationFailedEvent` | Inventory | Fired when stock is insufficient |
| `ShipmentCreatedEvent` | Shipping | Fired when a shipment is created |
| `ShipmentDispatchedEvent` | Shipping | Fired when a shipment is dispatched |
| `ShipmentDeliveredEvent` | Shipping | Fired when a shipment is delivered |

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker & Docker Compose](https://docs.docker.com/get-docker/)

### Option 1: Docker Compose (Recommended)

```bash
# Clone and navigate to the project
cd OrderManagement

# Start all services (SQL Server, RabbitMQ, API Gateway, all microservices)
docker-compose up -d

# Check all containers are running
docker-compose ps

# View logs
docker-compose logs -f
```

Services will be available at:

| Service | URL |
|---|---|
| API Gateway | http://localhost:7000 |
| Orders API + Swagger | http://localhost:5001/swagger |
| Inventory API + Swagger | http://localhost:5002/swagger |
| Shipping API + Swagger | http://localhost:5003/swagger |
| RabbitMQ Management UI | http://localhost:15672 |
| SQL Server | localhost:1433 |

> Allow 30–60 seconds for SQL Server and RabbitMQ health checks to pass before services start accepting traffic.

### Option 2: Local Development

```bash
# Restore all dependencies
dotnet restore

# Build the solution
dotnet build

# Run each service in a separate terminal
dotnet run --project src/Services/Orders/Orders.API
dotnet run --project src/Services/Inventory/Inventory.API
dotnet run --project src/Services/Shipping/Shipping.API

# Run the API Gateway in another terminal
dotnet run --project src/ApiGateway
```

> Ensure SQL Server and RabbitMQ are running locally and connection strings in `appsettings.json` are updated accordingly.

---

## API Reference

All endpoints are accessible through the API Gateway at `http://localhost:7000`.

### Orders

#### Create Order
```http
POST /api/orders
Content-Type: application/json

{
  "customerName": "Jane Smith",
  "customerEmail": "jane@example.com",
  "shippingAddress": "123 Main St, Springfield, USA",
  "lineItems": [
    {
      "sku": "PROD-001",
      "productName": "Widget Pro",
      "quantity": 2,
      "unitPrice": 49.99
    }
  ]
}
```
Response: `201 Created` with `{ "orderId": "...", "totalAmount": 99.98 }`

#### Get Order
```http
GET /api/orders/{orderId}
```
Response: `200 OK` with order details, status, and line items.

#### Confirm Order
```http
POST /api/orders/{orderId}/confirm
```
Response: `204 No Content`

---

### Inventory

#### Reserve Inventory
```http
POST /api/inventory/reserve
Content-Type: application/json

{
  "orderId": "{orderId}",
  "items": [
    { "sku": "PROD-001", "quantity": 2 }
  ]
}
```
Response: `200 OK` with `{ "orderId": "...", "isReserved": true }` or `400 Bad Request` if stock is insufficient.

#### Get Inventory by SKU
```http
GET /api/inventory/{sku}
```
Response: `200 OK` with stock levels including `quantityOnHand`, `quantityReserved`, and `availableQuantity`.

---

### Shipments

#### Create Shipment
```http
POST /api/shipments
Content-Type: application/json

{
  "orderId": "{orderId}",
  "shippingAddress": "123 Main St, Springfield, USA",
  "items": [
    { "sku": "PROD-001", "productName": "Widget Pro", "quantity": 2 }
  ]
}
```
Response: `201 Created` with `{ "shipmentId": "...", "orderId": "..." }`

#### Get Shipment
```http
GET /api/shipments/{shipmentId}
```
Response: `200 OK` with shipment details, status, and tracking number.

#### Dispatch Shipment
```http
POST /api/shipments/{shipmentId}/dispatch
Content-Type: application/json

{
  "trackingNumber": "TRK-20240101-001"
}
```
Response: `204 No Content`

---

## Configuration

### Environment Variables

Each service reads configuration from environment variables (set in `docker-compose.yml`) or `appsettings.json`:

| Variable | Description | Default |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | See below |
| `RabbitMq__Host` | RabbitMQ hostname | `rabbitmq` |

### Default Connection Strings

| Service | Database |
|---|---|
| Orders API | `Server=sqlserver;Database=OrdersDb;User Id=sa;Password=YourPassword123!;Encrypt=false;` |
| Inventory API | `Server=sqlserver;Database=InventoryDb;User Id=sa;Password=YourPassword123!;Encrypt=false;` |
| Shipping API | `Server=sqlserver;Database=ShippingDb;User Id=sa;Password=YourPassword123!;Encrypt=false;` |

> **Important:** Change all default credentials before deploying to any non-local environment.

---

## Development Commands

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run all tests
dotnet test

# Apply EF Core migrations (example for Orders)
dotnet ef migrations add InitialCreate --project src/Services/Orders/Orders.Infrastructure
dotnet ef database update --project src/Services/Orders/Orders.Infrastructure

# Docker
docker-compose up -d        # Start all services
docker-compose down         # Stop all services
docker-compose logs -f      # Stream logs
docker-compose ps           # Check container status
docker-compose down -v      # Stop and remove volumes
```

---

## Troubleshooting

**Services fail to start**
- Ensure ports `5001–5003`, `7000`, `1433`, `5672`, and `15672` are not in use
- Run `docker-compose ps` to verify all containers are healthy
- Run `docker-compose logs <service-name>` to inspect errors

**Database connection errors**
- SQL Server takes ~30 seconds to initialize — services wait for the health check to pass
- Verify with: `docker-compose logs sqlserver`
- Confirm the connection string matches the `SA_PASSWORD` in `docker-compose.yml`

**RabbitMQ connection issues**
- Verify RabbitMQ is healthy: `docker-compose logs rabbitmq`
- Access the management UI at http://localhost:15672 (credentials: `guest` / `guest`)
- Ensure the `RabbitMq__Host` environment variable matches the container name (`rabbitmq`)

**Inventory reservation returns `isReserved: false`**
- The SKU must exist in the `InventoryDb` with sufficient `AvailableQuantity`
- Seed inventory data before attempting reservations

---

## License

This project is provided for educational and commercial use.
