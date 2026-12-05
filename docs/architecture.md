# QTKD Architecture & Domain Design (`misd-qtkd`)

## 1. Component Overview

`QTKD.Api` follows a clean layered ASP.NET Core architecture with centralized RFC 7807 `ProblemDetails` exception handling:

```mermaid
flowchart LR
    Client["Swagger UI / Postman / .http"] --> Controllers["Controllers\n(Customers, Contracts, PriceLists)"]
    Controllers --> Services["Services\n(Business Logic & DTO Mapping)"]
    Services --> Repositories["Repositories\n(EF Core Queries)"]
    Repositories --> DbContext["QtkdDbContext\n(EF Core 10 + Fluent API)"]
    DbContext --> Postgres[("PostgreSQL 17\nQtkdDb :5432")]
    Middleware["GlobalExceptionHandler\n(RFC 7807 ProblemDetails)"] -. wraps .-> Controllers
```

### Layer Responsibilities

| Layer | Responsibility | Week 06 behavior |
| --- | --- | --- |
| **Controllers** | Route requests and bind request DTOs | Reads, creates, updates, and the contract submit action |
| **Services** | Apply business rules and map entities to response DTOs | Customer validation, contract rules CTR-01–03, and pricing validation |
| **Repositories** | Encapsulate EF Core reads and writes | Tracked writes, no-tracking reads, and row locks for contract transactions |
| **Data (`QtkdDbContext`)** | Configure PostgreSQL schema and deterministic seeds | Reuses the Week 05 migration for all four entities |
| **Middleware & Exceptions** | Return `ProblemDetails` with `traceId` | `400` for validation, `404` for missing resources, and `409` for business or uniqueness conflicts |

---

## 2. Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    Customers {
        uuid Id PK
        varchar(30) CustomerCode UK
        varchar(200) Name
        varchar(300) Address
        varchar(30) TaxCode "Filtered UK (IS NOT NULL)"
        varchar(150) Representative
        varchar(250) ContactInfo
        varchar(30) Status "Active | Suspended"
        timestamptz CreatedAt
    }

    Contracts {
        uuid Id PK
        varchar(50) ContractNo UK
        uuid CustomerId FK
        date StartDate
        date EndDate
        numeric Value "Precision (18,2), CHECK >= 0"
        varchar(1000) PaymentTerms
        varchar(2000) ServiceTerms
        varchar(500) AttachmentRef
        varchar(30) Status "Draft | PendingApproval | ..."
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }

    PriceLists {
        uuid Id PK
        varchar(200) Name
        date EffectiveDate
        date ExpiryDate
        varchar(30) Status "Draft | Submitted | Effective | ..."
        timestamptz CreatedAt
    }

    PriceItems {
        uuid Id PK
        uuid PriceListId FK
        varchar(50) ServiceCode "Composite UK (PriceListId, ServiceCode)"
        varchar(200) ServiceName
        varchar(50) Unit
        numeric UnitPrice "Precision (18,2), CHECK > 0"
    }

    Customers ||--o{ Contracts : "has (Restrict)"
    PriceLists ||--o{ PriceItems : "contains (Cascade)"
```

---

## 3. QTKD Schema Decisions

| Entity | Week 05 database rules |
| --- | --- |
| `Customer` | `CustomerCode` is unique, and `TaxCode` is unique when present. `Name` and `Address` are required. Default status is `Active`. |
| `Contract` | `ContractNo` is unique. Each contract belongs to one customer, and PostgreSQL restricts deletion of a referenced customer. Both dates may be absent or supplied as an ordered pair. `Value` may be absent or nonnegative. Default status is `Draft`. |
| `PriceList` | `Name` and `EffectiveDate` are required. `ExpiryDate` may be absent or on or after `EffectiveDate`. Default status is `Draft`. |
| `PriceItem` | Each item belongs to one price list. `ServiceCode` is unique within that list, and `UnitPrice` is positive. Deleting a price list cascades to its items. |

---

## 4. TH6 Contract Submission

- Contract create, edit, and submit use the same scoped database context. Edit and submit lock the contract row before checking its status. A shared lock on the referenced customer keeps its status stable until the contract transaction commits.
- A successful submit persists `PendingApproval` as the simulated approval handoff. A repeated request reads that state and receives `409 Conflict`. A failed validation exits the transaction before saving.
- For the demo, a nonblank `AttachmentRef` represents the required attachment. The API checks the reference text. File storage and approval processing are outside the Week 06 demo.

See the [TH6 API guide](th6-api.md) for the operation sequence and the US03/CTR-01–03 traceability table.
