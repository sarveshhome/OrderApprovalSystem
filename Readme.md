# Order Approval System

A .NET 10 Web API implementing a multi-layer order approval workflow with JWT authentication and SQL Server persistence.

## Architecture

Clean architecture with 4 projects:

| Project | Responsibility |
|---|---|
| `OrderApprovalSystem.Domain` | Entities (`Order`, `ApprovalLog`) |
| `OrderApprovalSystem.Application` | Business logic via MediatR |
| `OrderApprovalSystem.Infrastructure` | EF Core + SQL Server (`ApplicationDbContext`) |
| `OrderApprovalSystem.API` | ASP.NET Core Web API, JWT auth, Swagger |

## Tech Stack

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10 (SQL Server)
- MediatR 11
- JWT Bearer Authentication
- Swagger / Swashbuckle

## Prerequisites

- .NET 10 SDK
- SQL Server (local or remote)

## Getting Started

### 1. Configure the database connection

Edit `OrderApprovalSystem.API/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=OrderApprovalDB;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 2. Configure JWT

```json
"Jwt": {
  "Key": "YOUR_SECRET_KEY",
  "Issuer": "OrderApprovalAPI",
  "Audience": "OrderApprovalClient"
}
```

### 3. Apply migrations

```bash
dotnet ef migrations add InitialCreate --project OrderApprovalSystem.Infrastructure --startup-project OrderApprovalSystem.API
dotnet ef database update --project OrderApprovalSystem.Infrastructure --startup-project OrderApprovalSystem.API
```

### 4. Run the API

```bash
dotnet run --project OrderApprovalSystem.API
```

Swagger UI is available at `https://localhost:{port}/swagger`.

## Domain Model

### Order

| Field | Type | Description |
|---|---|---|
| `Id` | int | Primary key |
| `OrderNumber` | string | Unique order identifier |
| `Amount` | decimal | Order value |
| `Status` | string | Current approval status |
| `CreatedBy` | int | User ID of creator |
| `CreatedAt` | DateTime | Creation timestamp |
| `RowVersion` | byte[] | Optimistic concurrency token |

### ApprovalLog

| Field | Type | Description |
|---|---|---|
| `Id` | int | Primary key |
| `OrderId` | int | FK to Order |
| `ApprovedBy` | int | User ID of approver |
| `Role` | string | Role of approver |
| `Action` | string | Action taken (e.g. Approved, Rejected) |
| `ActionDate` | DateTime | Timestamp of action |

## Project Structure

```
OrderApprovalSystem/
├── OrderApprovalSystem.API/
│   ├── Program.cs
│   └── appsettings.json
├── OrderApprovalSystem.Application/
├── OrderApprovalSystem.Domain/
│   └── Entities/
│       ├── Order.cs
│       └── ApprovalLog.cs
├── OrderApprovalSystem.Infrastructure/
│   └── Persistence/
│       └── ApplicationDbContext.cs
└── OrderApprovalSystem.slnx
```


```
OrderApprovalSystem
│
├── OrderApprovalSystem.API
│   ├── Controllers
│   ├── Middleware
│   ├── Extensions
│   ├── appsettings.json
│   └── Program.cs
│
├── OrderApprovalSystem.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Services
│   ├── Features
│   └── Behaviors
│
├── OrderApprovalSystem.Domain
│   ├── Entities
│   ├── Enums
│   └── Common
│
├── OrderApprovalSystem.Infrastructure
│   ├── Persistence
│   ├── Repositories
│   ├── StoredProcedures
│   └── Authentication
│
└── OrderApprovalSystem.sln
```