# QTKD Commercial Management API (`misd-qtkd`)

Foundation repository for the **QTKD (Quản Trị Kinh Doanh)** subsystem across Phase 2 (Weeks 05–07). Built with **.NET 10**, **Entity Framework Core 10**, **PostgreSQL 17**, and **Swagger / OpenAPI**.

Week 05 establishes the PostgreSQL schema, deterministic seed data, layered read-only ASP.NET Core Web API (`Controllers -> Services -> Repositories -> QtkdDbContext`), RFC 7807 `ProblemDetails` exception handling, and technical documentation.

Week 06 adds customer maintenance, contract drafting and submission (US03), and basic pricing. It uses the Week 05 migration and seed data.

## Project Structure

```text
misd-qtkd/
├── QTKD.sln                         # Classic .NET solution
├── docker-compose.yml               # PostgreSQL 17 container (misd-qtkddb)
├── .env.example                     # Docker environment template
├── docs/
│   ├── architecture.md              # Architecture, ERD, and QTKD schema decisions
│   └── evidence/                    # Submission screenshots / verification artifacts
├── tests/                           # Reserved for Week 07 xUnit test projects
└── src/
    └── QTKD.Api/
        ├── Controllers/             # Customers, Contracts, PriceLists endpoints
        ├── DTOs/                    # Request validation and response contracts
        ├── Entities/                # Customer, Contract, PriceList, PriceItem & status enums
        ├── Data/
        │   ├── QtkdDbContext.cs
        │   └── Configurations/      # Fluent API schema & deterministic HasData seeds
        ├── Migrations/              # EF Core database migrations
        ├── Repositories/            # EF Core reads and writes
        ├── Services/                # Domain service layer & DTO mapping
        ├── Exceptions/              # Named domain exceptions
        ├── Middleware/              # GlobalExceptionHandler (RFC 7807 ProblemDetails)
        ├── Program.cs               # DI registration & HTTP pipeline
        └── QTKD.Api.http            # Sample HTTP verification requests
```

## Prerequisites

- **.NET SDK 10** (`10.0.402` or compatible 10.x)
- **EF Core CLI** (`dotnet tool install --global dotnet-ef --version 10.0.14`)
- **Docker Desktop** (or local PostgreSQL 17)
- **PowerShell** (for the commands below, run from `misd-qtkd/`)

## Setup & Configuration

### 1. Start PostgreSQL with Docker

Port `5432` is used by default. If an earlier course container (such as `misd-coursedb` from TH4) is still running on port `5432`, stop it first:

```powershell
docker stop misd-coursedb
```

Copy `.env.example` to `.env`, set a local `POSTGRES_PASSWORD` inside `.env`, and start the container:

```powershell
Copy-Item .env.example .env
# Edit .env and set POSTGRES_PASSWORD before starting Docker
docker compose up -d
docker ps
```

> **Note:** Never commit `.env` or place real passwords in `appsettings.json`, `docker-compose.yml`, or `.env.example`.

### 2. Configure the API Connection String (.NET User Secrets)

Store the connection string locally via `.NET User Secrets` (replacing `<password>` with the password set in `.env`):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=QtkdDb;Username=postgres;Password=<password>" --project src/QTKD.Api
```

In non-Development environments, supply the connection string using the `ConnectionStrings__DefaultConnection` environment variable.

### 3. Restore, Build, Migrate, and Run

```powershell
dotnet restore QTKD.sln
dotnet build QTKD.sln --no-restore
dotnet ef database update --project src/QTKD.Api
dotnet run --project src/QTKD.Api --launch-profile http --no-build
```

The API listens on `http://localhost:5280`.
- Swagger UI: `http://localhost:5280/swagger`
- OpenAPI JSON: `http://localhost:5280/swagger/v1/swagger.json`

## Available Endpoints

| Method | Endpoint | Description | Status Codes |
| --- | --- | --- | --- |
| `GET` | `/api/customers` | List all customers ordered by `CustomerCode` | `200` |
| `GET` / `PUT` | `/api/customers/{id}` | Read or update a customer | `200`, `400`, `404`, `409` |
| `POST` | `/api/customers` | Create an active customer | `201`, `400`, `409` |
| `GET` | `/api/contracts` | List all contracts ordered by `ContractNo` | `200` |
| `GET` | `/api/contracts/{id}` | Retrieve a contract by GUID | `200`, `404` |
| `POST` | `/api/contracts` | Save a draft contract | `201`, `400`, `409` |
| `PUT` | `/api/contracts/{id}` | Update a draft or returned contract | `200`, `400`, `404`, `409` |
| `POST` | `/api/contracts/{id}/submit` | Move a complete draft to `PendingApproval` | `200`, `400`, `404`, `409` |
| `GET` | `/api/pricelists` | List all price lists with ordered service items | `200` |
| `POST` | `/api/pricelists` | Create a draft price list | `201`, `400` |
| `GET` | `/api/pricelists/{id}` | Read a price list with its items | `200`, `404` |
| `GET` / `POST` | `/api/pricelists/{id}/items` | List items or add an item to the list | `200`, `201`, `400`, `404`, `409` |
| `GET` | `/api/pricelists/{id}/items/{itemId}` | Read an item within its parent list | `200`, `404` |

Run the named TH6 requests in order using [QTKD.Api.http](src/QTKD.Api/QTKD.Api.http), or follow the same sequence in Swagger. The [TH6 API guide](docs/th6-api.md) includes request and response examples and the US03 rule traceability table.

## Verify PostgreSQL Schema & Seed Data

Run this PowerShell block to verify the schema and seed data using `psql` inside the `misd-qtkddb` container. The here-string preserves PostgreSQL's quoted identifiers.

```powershell
@'
\dt
\d+ "Contracts"
\d+ "PriceItems"
SELECT "Id", "CustomerCode", "Name", "Status" FROM "Customers" ORDER BY "CustomerCode";
SELECT "Id", "ContractNo", "CustomerId", "Status" FROM "Contracts" ORDER BY "ContractNo";
SELECT pl."Name", pi."ServiceCode", pi."UnitPrice"
FROM "PriceLists" pl JOIN "PriceItems" pi ON pl."Id" = pi."PriceListId"
ORDER BY pl."Name", pi."ServiceCode";
'@ | docker exec -i misd-qtkddb psql -X -v ON_ERROR_STOP=1 -P pager=off -U postgres -d QtkdDb
```

Expected seeded rows:
- **Customers (2):** `KH-2026-001` (*Công ty Minh Phát*), `KH-2026-002` (*Công ty TNHH Vận Tải Biển Đông*) — both `Active`.
- **Contracts (1):** `HD-2026-018` (`33333333-3333-3333-3333-333333333333`, `Draft`) linked to `KH-2026-001`.
- **PriceLists (1) & PriceItems (2):** *Bảng giá dịch vụ logistics Q2/2026* (`Effective`) with `SVC-LOAD-20` (`1,500,000`) and `SVC-STORE-DAY` (`250,000`).

## TH6 Submission Evidence

- [Customer and draft creation, rejected submit, and unchanged PostgreSQL row](docs/evidence/th6-01-submit-rejected.png)
- [Completed draft, successful submit, and PostgreSQL confirmation](docs/evidence/th6-02-submit-accepted.png)
