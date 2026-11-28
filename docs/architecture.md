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

| Layer | Responsibility | Week 05 Scope |
| --- | --- | --- |
| **Controllers** | Route HTTP requests, bind parameters, return typed `ActionResult` responses | Read-only `GET` endpoints for Customers, Contracts, and Price Lists |
| **Services** | Own application rules, map entities to DTOs, raise domain exceptions (`EntityNotFoundException`) | Read queries + `404` exception on missing contract |
| **Repositories** | Encapsulate `AsNoTracking()` EF Core queries and eager-loading (`Include`) | Deterministic ordering and relational projection |
| **Data (`QtkdDbContext`)** | Configure PostgreSQL schema via Fluent API (`IEntityTypeConfiguration<T>`) and deterministic `HasData` seeds | `Customers`, `Contracts`, `PriceLists`, `PriceItems` |
| **Middleware & Exceptions** | Translate domain exceptions into RFC 7807 `ProblemDetails` with `traceId` | `400`, `404`, `409`, and `500` mappings ready for Weeks 05–06 |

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
        numeric(18,2) Value "CHECK >= 0"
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
        numeric(18,2) UnitPrice "CHECK > 0"
    }

    Customers ||--o{ Contracts : "has (Restrict)"
    PriceLists ||--o{ PriceItems : "contains (Cascade)"
```

---

## 3. Phase 1 (`LogiFlow`) Alignment

The schema aligns directly with Phase 1 domain modeling (`LogiFlow/docs/design/02-models/sprint-01-v1.0/class-ho-so.puml`):

| Phase 1 Concept (`class-ho-so.puml`) | Week 05 Entity / Column | Database & Domain Rule |
| --- | --- | --- |
| `KhachHang.dinhDanh` (`UUID`) | `Customer.Id` (`Guid`) | Primary key |
| `KhachHang.maKhachHang` | `Customer.CustomerCode` | Required, max 30, unique index |
| `KhachHang.ten` & `diaChi` (D-006) | `Customer.Name`, `Customer.Address` | Required (`NOT NULL`) |
| `KhachHang.maSoThue` (unique if present) | `Customer.TaxCode` | Optional, filtered unique index (`"TaxCode" IS NOT NULL`) |
| `KhachHang.trangThai` | `Customer.Status` | String enum (`Active`, `Suspended`), default `Active` |
| `HopDong` (`1` Customer to `0..*` Contracts) | `Contract.CustomerId` | FK with `DeleteBehavior.Restrict` |
| `HopDong.ngayBatDauHieuLuc` / `ngayKetThucHieuLuc` (H5) | `Contract.StartDate`, `Contract.EndDate` | Check constraint `CK_Contracts_Dates`: both null or both set with `StartDate <= EndDate` |
| `HopDong.giaTri` (H5 non-negative Money) | `Contract.Value` | `numeric(18,2)`, check constraint `CK_Contracts_Value`: `NULL` or `>= 0` |
| `TepDinhKem` (`H4` / `Q-010D`) | `Contract.AttachmentRef` | Lightweight nullable document reference (`varchar(500)`) |

---

## 4. Documented Assumptions & Week 06/07 Readiness

1. **Contract Approval Status Mapping:** `ContractStatus.PendingApproval` represents the Phase 1 `Submitted` / `Under Review` approval state after a `Draft` contract is submitted.
2. **Attachment Representation (`CTR-02`):** Per Phase 1 note `Q-010D`, full attachment entity lifecycle and file storage are deferred. `Contract.AttachmentRef` stores a lightweight document path/reference so Week 06 `CTR-02` submission checks can validate attachment presence cleanly without breaking migrations.
3. **Week 05 Read-Only Boundary:** Mutation endpoints (`POST`/`PUT`/`DELETE`, `POST /api/contracts/{id}/submit`, and `CTR-01`–`CTR-03` enforcement) are intentionally omitted in Week 05 and will build directly onto this repository and `QtkdDbContext` in Week 06, followed by xUnit test coverage in `tests/` in Week 07.
4. **Pre-wired Exceptions:** `BusinessRuleException` (`409 Conflict`) and `DomainValidationException` (`400 Bad Request`) are already handled in `GlobalExceptionHandler` so Week 06 business rules plug in without refactoring the error pipeline.
