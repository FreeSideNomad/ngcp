# NGCP Solution Structure Design

> **Status**: DRAFT
> **Date**: 2026-02-03
> **Prerequisites**: [technology-ADR.md](./technology-ADR.md), [core-library-design.md](./core-library-design.md)

## 1. Executive Summary

This document defines the solution structure for the NGCP (Next-Generation Core Platform) - a configuration-driven core banking platform. The solution compiles into a **single executable** that runs in different **roles** (Worker, API, UI), uses **PGMQ** (PostgreSQL-based message queue) for command processing, and leverages **.NET Aspire** for development and testing orchestration.

The architecture supports **multiple bounded contexts** in a mono repo structure, with **Account Servicing** as the primary bounded context. Additional bounded contexts (Customer, Payments, General Ledger) will be added as the platform evolves.

### Key Design Decisions

| Decision | Choice | Rationale |
|----------|--------|-----------|
| **Deployment Unit** | Single executable | Simplified deployment, container-friendly |
| **Role Selection** | CLI args + env vars | Flexible for both CLI and container deployments |
| **Message Queue** | PGMQ (PostgreSQL) | Single database, no Kafka infrastructure |
| **Dev Orchestration** | .NET Aspire | Built-in dashboard, service discovery |
| **Test Infrastructure** | Aspire + Testcontainers | Consistent dev/test environments |
| **BC Structure** | Layered per BC | BC.Domain, BC.Application, BC.Infrastructure |
| **Host Composition** | Single host | References all BC modules |
| **BC Integration** | Events + Contracts | PGMQ for events, shared contracts for queries |

---

## 2. Multi-Bounded-Context Architecture

### 2.1 Conceptual Model

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         NGCP.Host (Single Executable)                   │
├─────────────────────────────────────────────────────────────────────────┤
│  ┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐      │
│  │   NGCP.Api      │    │  NGCP.Worker    │    │   NGCP.Web      │      │
│  │  (composes all  │    │  (composes all  │    │  (composes all  │      │
│  │  BC endpoints)  │    │  BC handlers)   │    │  BC pages)      │      │
│  └────────┬────────┘    └────────┬────────┘    └────────┬────────┘      │
│           │                      │                      │               │
│  ┌────────┴──────────────────────┴──────────────────────┴────────┐      │
│  │                    Bounded Contexts                           │      │
│  │  ┌────────────────┐  ┌────────────────┐  ┌────────────────┐   │      │
│  │  │AccountServicing│  │    Customer    │  │   Payments     │   │      │
│  │  │  .Domain       │  │  .Domain       │  │  .Domain       │   │      │
│  │  │  .Application  │  │  .Application  │  │  .Application  │   │      │
│  │  │  .Infrastructure│ │  .Infrastructure│ │  .Infrastructure│  │      │
│  │  │  .Contracts    │  │  .Contracts    │  │  .Contracts    │   │      │
│  │  └────────────────┘  └────────────────┘  └────────────────┘   │      │
│  └───────────────────────────────────────────────────────────────┘      │
│                                   │                                      │
│  ┌───────────────────────────────────────────────────────────────┐      │
│  │                    Shared (Cross-Cutting)                      │      │
│  │  ┌─────────────┐  ┌─────────────────┐  ┌──────────────────┐   │      │
│  │  │SharedKernel │  │SharedInfrastructure│ │ ServiceDefaults │   │      │
│  │  │ (primitives)│  │  (PGMQ, Marten) │  │ (Aspire config) │   │      │
│  │  └─────────────┘  └─────────────────┘  └──────────────────┘   │      │
│  └───────────────────────────────────────────────────────────────┘      │
└─────────────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    ┌─────────────────┐
                    │   PostgreSQL    │
                    │   • Marten DB   │
                    │   • PGMQ Queues │
                    └─────────────────┘
```

### 2.2 Single Executable, Multiple Roles

The platform compiles to a single executable (`NGCP.Host`) that can run in different modes:

```bash
# Production: separate containers per role
ngcp --role worker     # Scheduled tasks + PGMQ message handlers
ngcp --role api        # Command APIs (validate → enqueue) + Query APIs
ngcp --role ui         # Admin UI (Razor Pages + Tailwind)

# Development: all-in-one mode
ngcp --role all        # Runs all roles in single process (default)
```

### 2.3 Role Selection Priority

```
1. CLI argument:        --role worker
2. Environment variable: NGCP_ROLE=worker
3. Default:              all (development mode)
```

---

## 3. Directory Structure (Multi-BC)

```
ngcp/
├── src/
│   │
│   ├── Shared/                                    # Cross-cutting concerns
│   │   ├── NGCP.SharedKernel/                     # Minimal shared domain types
│   │   │   ├── Primitives/                        # Money, Percentage, DateRange
│   │   │   ├── Abstractions/                      # IAggregateRoot, IEntity
│   │   │   └── Events/                            # IDomainEvent, IIntegrationEvent
│   │   │
│   │   ├── NGCP.SharedInfrastructure/             # Shared infra (PGMQ, Marten base)
│   │   │   ├── Messaging/                         # IPgmqClient, PgmqClient
│   │   │   ├── Persistence/                       # MartenConfiguration base
│   │   │   └── EventSourcing/                     # Event store abstractions
│   │   │
│   │   └── NGCP.ServiceDefaults/                  # Aspire shared config
│   │       └── Extensions.cs
│   │
│   ├── BoundedContexts/
│   │   │
│   │   ├── AccountServicing/                      # BC: Account Servicing (primary)
│   │   │   ├── AccountServicing.Domain/           # Pure domain (zero deps)
│   │   │   │   ├── Primitives/                    # BC-specific value objects
│   │   │   │   ├── Configuration/                 # AccountType, RateType, etc.
│   │   │   │   ├── Runtime/                       # Account, Position, Transaction
│   │   │   │   ├── Expressions/                   # Flee engine, BankingFunctions
│   │   │   │   ├── Valuation/                     # AccountValuation, forecasting
│   │   │   │   ├── Calendar/                      # Business day calculations
│   │   │   │   └── Amortization/                  # BrentSolver
│   │   │   │
│   │   │   ├── AccountServicing.Application/      # Handlers, services
│   │   │   │   ├── Commands/
│   │   │   │   ├── Queries/
│   │   │   │   ├── Handlers/
│   │   │   │   ├── Services/
│   │   │   │   └── Workflows/
│   │   │   │
│   │   │   ├── AccountServicing.Infrastructure/   # Persistence, external
│   │   │   │   ├── Persistence/                   # Marten repos for this BC
│   │   │   │   ├── EventStore/                    # Event sourcing config
│   │   │   │   └── ExternalServices/              # Anti-corruption layer
│   │   │   │
│   │   │   ├── AccountServicing.Contracts/        # Public API for other BCs
│   │   │   │   ├── Events/                        # AccountCreated, TransactionPosted
│   │   │   │   ├── Commands/                      # CreateAccountCommand (public)
│   │   │   │   └── Queries/                       # GetAccountQuery, DTOs
│   │   │   │
│   │   │   └── AccountServicing.Module/           # DI composition root
│   │   │       └── AccountServicingModule.cs      # AddAccountServicing()
│   │   │
│   │   ├── Customer/                              # BC: Customer (future)
│   │   │   ├── Customer.Domain/
│   │   │   ├── Customer.Application/
│   │   │   ├── Customer.Infrastructure/
│   │   │   ├── Customer.Contracts/
│   │   │   └── Customer.Module/
│   │   │
│   │   └── Payments/                              # BC: Payments (future)
│   │       ├── Payments.Domain/
│   │       ├── Payments.Application/
│   │       ├── Payments.Infrastructure/
│   │       ├── Payments.Contracts/
│   │       └── Payments.Module/
│   │
│   ├── Host/
│   │   ├── NGCP.Api/                              # API (composes all BC endpoints)
│   │   │   ├── Endpoints/
│   │   │   │   ├── AccountServicing/              # Grouped by BC
│   │   │   │   ├── Customer/
│   │   │   │   └── Payments/
│   │   │   ├── Middleware/
│   │   │   └── Composition/
│   │   │       └── ApiModuleExtensions.cs
│   │   │
│   │   ├── NGCP.Worker/                           # Worker (composes all BC handlers)
│   │   │   ├── Handlers/
│   │   │   │   ├── AccountServicing/
│   │   │   │   ├── Customer/
│   │   │   │   └── Payments/
│   │   │   ├── ScheduledTasks/
│   │   │   └── Composition/
│   │   │       └── WorkerModuleExtensions.cs
│   │   │
│   │   ├── NGCP.Web/                              # UI (composes all BC pages)
│   │   │   ├── Pages/
│   │   │   │   ├── AccountServicing/              # Grouped by BC
│   │   │   │   │   ├── Accounts/
│   │   │   │   │   └── Products/
│   │   │   │   ├── Customer/
│   │   │   │   └── Payments/
│   │   │   ├── wwwroot/
│   │   │   └── Composition/
│   │   │       └── WebModuleExtensions.cs
│   │   │
│   │   ├── NGCP.Host/                             # Single executable
│   │   │   ├── Program.cs
│   │   │   └── appsettings.json
│   │   │
│   │   └── NGCP.AppHost/                          # Aspire orchestration
│   │       └── Program.cs
│   │
├── tests/
│   ├── BoundedContexts/
│   │   ├── AccountServicing.Domain.Tests/
│   │   ├── AccountServicing.Application.Tests/
│   │   ├── Customer.Domain.Tests/
│   │   └── Payments.Domain.Tests/
│   ├── Integration/
│   │   └── NGCP.Integration.Tests/
│   └── Architecture/
│       └── NGCP.Architecture.Tests/
│
├── config/
│   └── products/
│
├── docker/
│   ├── Dockerfile
│   └── docker-compose.yml
│
├── docs/
│   └── design/
│
├── NGCP.sln
├── Directory.Build.props
├── Directory.Packages.props
└── global.json
```

---

## 4. Project Dependencies (Multi-BC)

### 4.1 Dependency Graph

```
                    ┌─────────────────────────────────────┐
                    │           NGCP.Host                  │
                    └────────────────┬────────────────────┘
                                     │
         ┌───────────────────────────┼───────────────────────────┐
         │                           │                           │
         ▼                           ▼                           ▼
   ┌──────────┐               ┌──────────┐               ┌──────────┐
   │ NGCP.Api │               │NGCP.Worker│              │ NGCP.Web │
   └────┬─────┘               └────┬─────┘               └────┬─────┘
        │                          │                          │
        └──────────────────────────┼──────────────────────────┘
                                   │
                    ┌──────────────┴──────────────┐
                    │                             │
                    ▼                             ▼
        ┌───────────────────┐         ┌───────────────────┐
        │ AccountServicing  │         │     Customer      │
        │     .Module       │         │     .Module       │
        └─────────┬─────────┘         └─────────┬─────────┘
                  │                             │
    ┌─────────────┼─────────────┐   ┌───────────┼───────────┐
    │             │             │   │           │           │
    ▼             ▼             ▼   ▼           ▼           ▼
┌────────┐  ┌────────────┐  ┌──────────┐  ┌────────┐  ┌────────────┐
│.Domain │  │.Application│  │.Infra    │  │.Domain │  │.Application│
└────┬───┘  └─────┬──────┘  └────┬─────┘  └────┬───┘  └─────┬──────┘
     │            │              │             │            │
     │            │              ▼             │            │
     │            │    ┌──────────────────┐    │            │
     │            └───►│ .Contracts       │◄───┘            │
     │                 │ (cross-BC refs)  │                 │
     │                 └────────┬─────────┘                 │
     │                          │                           │
     └──────────────────────────┼───────────────────────────┘
                                ▼
                    ┌───────────────────────┐
                    │   NGCP.SharedKernel   │
                    │ (minimal shared types)│
                    └───────────────────────┘
```

### 4.2 Allowed References

| Project | Can Reference |
|---------|---------------|
| `AccountServicing.Domain` | `SharedKernel` only |
| `AccountServicing.Application` | `.Domain`, `.Contracts`, `SharedKernel` |
| `AccountServicing.Infrastructure` | `.Domain`, `.Application`, `SharedInfrastructure` |
| `AccountServicing.Contracts` | `SharedKernel` only |
| `AccountServicing.Module` | All of the above |
| `Customer.Application` | `Customer.Domain`, `AccountServicing.Contracts` (for queries) |

### 4.3 Forbidden References

```
❌ AccountServicing.Domain → Customer.Domain (direct BC coupling)
❌ AccountServicing.Domain → Any.Infrastructure (dependency inversion)
❌ AccountServicing.Domain → Any external NuGet (pure domain, except Flee)
```

### 4.4 Project References Summary

| Project | References | NuGet Dependencies |
|---------|------------|-------------------|
| `NGCP.SharedKernel` | None | None |
| `AccountServicing.Domain` | `SharedKernel` | `Flee`, `YamlDotNet` |
| `AccountServicing.Application` | `.Domain`, `.Contracts` | `FluentValidation` |
| `AccountServicing.Infrastructure` | `.Domain`, `.Application`, `SharedInfrastructure` | `Marten` |
| `AccountServicing.Contracts` | `SharedKernel` | None |
| `AccountServicing.Module` | All BC projects | None |
| `NGCP.SharedInfrastructure` | `SharedKernel` | `Marten`, `Npgsql` |
| `NGCP.Api` | All BC Modules | `Swashbuckle` |
| `NGCP.Worker` | All BC Modules | None |
| `NGCP.Web` | All BC Modules | None |
| `NGCP.Host` | `Api`, `Worker`, `Web` | `Aspire.Hosting` |

---

## 5. BC Communication Patterns

### 5.1 Communication Options

| Pattern | Use Case | Mechanism |
|---------|----------|-----------|
| **Shared Contracts** | Cross-BC queries | Direct service calls via interfaces |
| **Commands via PGMQ** | Async command processing | Single consumer per queue |
| **Event Store Subscriptions** | React to other BC's events | Marten async projections |

> **Note**: PGMQ is a message queue with single-consumer semantics, not pub/sub. Each message is processed by exactly one consumer. For fan-out scenarios where multiple BCs need to react to the same event, use Marten's event store subscriptions instead.

### 5.2 Shared Contracts (for cross-BC queries)

Bounded contexts can query each other via shared contracts:

```csharp
// AccountServicing.Contracts/Queries/GetAccountSummaryQuery.cs
public record GetAccountSummaryQuery(Guid AccountId) : IQuery<AccountSummaryDto>;

public record AccountSummaryDto
{
    public Guid AccountId { get; init; }
    public string AccountNumber { get; init; }
    public decimal Balance { get; init; }
    public string Status { get; init; }
}

// Customer.Application/Services/CustomerAccountService.cs
public class CustomerAccountService
{
    private readonly IQueryBus _queryBus;  // Cross-BC query via contracts

    public async Task<CustomerDashboard> GetDashboard(string customerId)
    {
        var accounts = await _queryBus.Send(new GetCustomerAccountsQuery(customerId));
        return new CustomerDashboard { Accounts = accounts };
    }
}
```

### 5.3 Event Store Subscriptions (for cross-BC reactions)

When one BC needs to react to events from another BC, use Marten's async daemon to subscribe to the event store:

```csharp
// AccountServicing publishes domain events to Marten event store
// (not PGMQ - these are stored events, not queued messages)

// Payments.Infrastructure/Projections/AccountCreatedProjection.cs
public class PaymentsAccountProjection : IProjection
{
    public void Apply(AccountCreatedEvent @event, IDocumentOperations ops)
    {
        // Create a pending task for the Payments BC to process
        ops.Store(new PendingPaymentSetup
        {
            AccountId = @event.AccountId,
            CustomerId = @event.CustomerId,
            CreatedAt = DateTime.UtcNow
        });
    }
}

// Payments worker processes PendingPaymentSetup records
```

### 5.4 Communication Flow

```
┌─────────────────────────────────────────────────────────────────────┐
│                    AccountServicing BC                               │
│                                                                      │
│  Command (PGMQ) ──► Handler ──► Domain ──► Events (Marten Store)    │
└──────────────────────────────────────────────────│──────────────────┘
                                                   │
                                                   ▼
                                        ┌─────────────────────┐
                                        │  Marten Event Store │
                                        │  (append-only log)  │
                                        └──────────┬──────────┘
                                                   │
                              ┌────────────────────┼────────────────────┐
                              │ Async Projections  │                    │
                              ▼                    ▼                    ▼
                    ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐
                    │  Customer BC    │  │  Payments BC    │  │ GeneralLedger BC│
                    │  (projection)   │  │  (projection)   │  │  (projection)   │
                    └─────────────────┘  └─────────────────┘  └─────────────────┘
```

This approach:
- Uses PGMQ for **commands** (single consumer, guaranteed processing)
- Uses Marten event store for **events** (multiple subscribers via projections)
- Keeps BCs decoupled while allowing reactions to cross-BC events

---

## 6. Module Registration Pattern

### 6.1 AccountServicing.Module/AccountServicingModule.cs

Each bounded context exposes a module for DI composition:

```csharp
namespace AccountServicing.Module;

public static class AccountServicingModule
{
    public static IServiceCollection AddAccountServicing(
        this IServiceCollection services,
        IConfiguration config)
    {
        // Domain services
        services.AddScoped<IExpressionEngine, FleeExpressionEngine>();
        services.AddScoped<IAmortizationSolver, BrentSolver>();

        // Application handlers
        services.AddScoped<CreateAccountHandler>();
        services.AddScoped<PostTransactionHandler>();

        // Infrastructure
        services.AddScoped<IAccountRepository, MartenAccountRepository>();

        return services;
    }

    public static IEndpointRouteBuilder MapAccountServicingEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accounts").WithTags("Account Servicing");

        group.MapPost("/", CreateAccountEndpoint.Handle);
        group.MapGet("/{id}", GetAccountEndpoint.Handle);
        group.MapPost("/{id}/transactions", PostTransactionEndpoint.Handle);

        return app;
    }

    public static IServiceCollection AddAccountServicingWorker(
        this IServiceCollection services)
    {
        services.AddScoped<CreateAccountMessageHandler>();
        services.AddScoped<PostTransactionMessageHandler>();
        services.AddScoped<AccrueInterestMessageHandler>();

        return services;
    }
}
```

### 6.2 Host/Program.cs Composition

```csharp
var builder = WebApplication.CreateBuilder(args);

// Determine role: CLI argument takes precedence over environment variable
var role = RoleConfiguration.GetRole(args)
    ?? Environment.GetEnvironmentVariable("NGCP_ROLE")
    ?? "all";

Console.WriteLine($"Starting NGCP with role: {role}");

// ── Shared Infrastructure (Always) ─────────────────────────────────
builder.Services.AddSharedInfrastructure(builder.Configuration);

// ── Bounded Context Modules (Always) ───────────────────────────────
builder.Services.AddAccountServicing(builder.Configuration);
builder.Services.AddCustomer(builder.Configuration);        // future
builder.Services.AddPayments(builder.Configuration);        // future

// ── Role-Specific Services ─────────────────────────────────────────
if (role is "api" or "all")
{
    builder.Services.AddApiServices();
}

if (role is "worker" or "all")
{
    builder.Services.AddAccountServicingWorker();
    builder.Services.AddCustomerWorker();                   // future
    builder.Services.AddPaymentsWorker();                   // future
    builder.Services.AddWorkerServices(builder.Configuration);
}

if (role is "ui" or "all")
{
    builder.Services.AddWebServices();
}

// ── Health Checks ──────────────────────────────────────────────────
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("postgres")!)
    .AddCheck<PgmqHealthCheck>("pgmq");

var app = builder.Build();

// ── Middleware ─────────────────────────────────────────────────────
app.UseExceptionHandler("/error");
app.UseHealthChecks("/health");

if (role is "api" or "all")
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Map all BC endpoints
    app.MapAccountServicingEndpoints();
    app.MapCustomerEndpoints();                             // future
    app.MapPaymentsEndpoints();                             // future
}

if (role is "ui" or "all")
{
    app.UseStaticFiles();
    app.UseRouting();
    app.MapRazorPages();
}

await app.RunAsync();
```

---

## 7. Architecture Enforcement

### 7.1 Architecture Tests

```csharp
// Tests/Architecture/NGCP.Architecture.Tests/DependencyTests.cs
namespace NGCP.Architecture.Tests;

public class DependencyTests
{
    [Fact]
    public void Domain_ShouldNotReference_Infrastructure()
    {
        var domainAssemblies = Types.InNamespace("*.Domain");
        var result = domainAssemblies
            .Should()
            .NotHaveDependencyOn("*.Infrastructure")
            .GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Domain_ShouldOnlyReference_SharedKernel()
    {
        var result = Types.InAssembly(typeof(Account).Assembly)
            .Should()
            .OnlyHaveDependenciesOn(
                "AccountServicing.Domain",
                "NGCP.SharedKernel",
                "System",
                "Flee")  // Expression engine exception
            .GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void BoundedContexts_ShouldNotCrossReference_Domains()
    {
        var result = Types.InAssembly(typeof(Account).Assembly)
            .Should()
            .NotHaveDependencyOn("Customer.Domain")
            .And()
            .NotHaveDependencyOn("Payments.Domain")
            .GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Contracts_ShouldOnlyReference_SharedKernel()
    {
        var result = Types.InNamespace("*.Contracts")
            .Should()
            .OnlyHaveDependenciesOn(
                "*.Contracts",
                "NGCP.SharedKernel",
                "System")
            .GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_CanReference_OtherBC_Contracts()
    {
        // This is allowed - Application can use other BC's Contracts
        var result = Types.InAssembly(typeof(CustomerAccountService).Assembly)
            .That()
            .HaveDependencyOn("AccountServicing.Contracts")
            .Should()
            .Exist()
            .GetResult();
        // No assertion - just documenting the allowed pattern
    }

    [Fact]
    public void Infrastructure_ShouldNotReference_Api()
    {
        var result = Types.InNamespace("*.Infrastructure")
            .Should()
            .NotHaveDependencyOn("NGCP.Api")
            .GetResult();
        Assert.True(result.IsSuccessful);
    }
}
```

### 7.2 Dependency Rules Summary

| Rule | Description |
|------|-------------|
| Domain Isolation | Domain projects have zero infrastructure dependencies |
| BC Boundaries | BCs communicate only via Contracts or PGMQ events |
| Contracts Purity | Contracts only reference SharedKernel |
| Module Composition | Modules can reference all layers within their BC |
| Host Composition | API/Worker/Web compose modules from multiple BCs |

---

## 8. PGMQ Integration

### 8.1 Overview

PGMQ (PostgreSQL Message Queue) provides reliable message queuing without additional infrastructure. Commands are enqueued by the API role and processed by the Worker role.

### 8.2 Command Flow

```
┌─────────────────────────────────────────────────────────────────────┐
│                           API ROLE                                   │
│                                                                      │
│  HTTP Request → Validate → Serialize Command → Enqueue to PGMQ      │
│       │                                              │               │
│       ▼                                              ▼               │
│  HTTP 202 Accepted                          PostgreSQL PGMQ Table    │
│  (with Command ID)                                   │               │
└──────────────────────────────────────────────────────│───────────────┘
                                                       │
                                                       ▼
┌──────────────────────────────────────────────────────│───────────────┐
│                         WORKER ROLE                  │               │
│                                                      │               │
│  PgmqConsumerService → Dequeue → Deserialize → Handle → Store Events│
│                                                                      │
└─────────────────────────────────────────────────────────────────────┘
```

### 8.3 Queue Names

```csharp
namespace NGCP.SharedInfrastructure.Messaging;

public static class QueueNames
{
    public const string Commands = "ngcp_commands";
    public const string Events = "ngcp_events";
    public const string DeadLetter = "ngcp_dlq";

    // Per-BC queues (optional, for priority/isolation)
    public const string AccountServicingCommands = "ngcp_account_servicing_commands";
    public const string CustomerCommands = "ngcp_customer_commands";
    public const string PaymentsCommands = "ngcp_payments_commands";
}
```

### 8.4 IPgmqClient Interface

```csharp
namespace NGCP.SharedInfrastructure.Messaging;

public interface IPgmqClient
{
    /// <summary>
    /// Creates a queue if it doesn't exist.
    /// </summary>
    Task CreateQueueAsync(string queueName, CancellationToken ct = default);

    /// <summary>
    /// Sends a message to the specified queue.
    /// </summary>
    Task<long> SendAsync<T>(string queueName, T message, CancellationToken ct = default)
        where T : class;

    /// <summary>
    /// Sends a message with a delay.
    /// </summary>
    Task<long> SendAsync<T>(string queueName, T message, TimeSpan delay, CancellationToken ct = default)
        where T : class;

    /// <summary>
    /// Reads a message without removing it (for peek).
    /// </summary>
    Task<PgmqMessage<T>?> ReadAsync<T>(string queueName, TimeSpan visibilityTimeout, CancellationToken ct = default)
        where T : class;

    /// <summary>
    /// Reads and removes a message from the queue.
    /// </summary>
    Task<PgmqMessage<T>?> PopAsync<T>(string queueName, CancellationToken ct = default)
        where T : class;

    /// <summary>
    /// Deletes a message by ID (after successful processing).
    /// </summary>
    Task DeleteAsync(string queueName, long messageId, CancellationToken ct = default);

    /// <summary>
    /// Archives a message (moves to archive table).
    /// </summary>
    Task ArchiveAsync(string queueName, long messageId, CancellationToken ct = default);
}

public record PgmqMessage<T>(long MessageId, T Payload, int ReadCount, DateTime EnqueuedAt);
```

### 8.5 PgmqClient Implementation

```csharp
namespace NGCP.SharedInfrastructure.Messaging;

using Npgsql;
using System.Text.Json;

public class PgmqClient : IPgmqClient
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly JsonSerializerOptions _jsonOptions;

    public PgmqClient(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task CreateQueueAsync(string queueName, CancellationToken ct = default)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT pgmq.create($1)";
        cmd.Parameters.AddWithValue(queueName);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<long> SendAsync<T>(string queueName, T message, CancellationToken ct = default)
        where T : class
    {
        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT pgmq.send($1, $2::jsonb)";
        cmd.Parameters.AddWithValue(queueName);
        cmd.Parameters.AddWithValue(JsonSerializer.Serialize(message, _jsonOptions));

        var result = await cmd.ExecuteScalarAsync(ct);
        return (long)result!;
    }

    public async Task<PgmqMessage<T>?> PopAsync<T>(string queueName, CancellationToken ct = default)
        where T : class
    {
        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM pgmq.pop($1)";
        cmd.Parameters.AddWithValue(queueName);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            return null;

        var messageId = reader.GetInt64(0);
        var payload = JsonSerializer.Deserialize<T>(reader.GetString(1), _jsonOptions)!;
        var readCount = reader.GetInt32(2);
        var enqueuedAt = reader.GetDateTime(3);

        return new PgmqMessage<T>(messageId, payload, readCount, enqueuedAt);
    }

    public async Task DeleteAsync(string queueName, long messageId, CancellationToken ct = default)
    {
        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT pgmq.delete($1, $2)";
        cmd.Parameters.AddWithValue(queueName);
        cmd.Parameters.AddWithValue(messageId);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    // ... other methods
}
```

### 8.6 Command Envelope

```csharp
namespace NGCP.SharedInfrastructure.Messaging.Messages;

/// <summary>
/// Wrapper for commands sent via PGMQ.
/// </summary>
public record CommandEnvelope
{
    public required Guid CommandId { get; init; }
    public required string CommandType { get; init; }
    public required string Payload { get; init; }
    public required string CorrelationId { get; init; }
    public required string UserId { get; init; }
    public required DateTime Timestamp { get; init; }

    public static CommandEnvelope Create<T>(T command, string correlationId, string userId)
        where T : class
    {
        return new CommandEnvelope
        {
            CommandId = Guid.NewGuid(),
            CommandType = typeof(T).FullName!,
            Payload = JsonSerializer.Serialize(command),
            CorrelationId = correlationId,
            UserId = userId,
            Timestamp = DateTime.UtcNow
        };
    }

    public T DeserializePayload<T>() where T : class =>
        JsonSerializer.Deserialize<T>(Payload)!;
}
```

### 8.7 PgmqConsumerService (Worker Role)

```csharp
namespace NGCP.Worker.HostedServices;

public class PgmqConsumerService : BackgroundService
{
    private readonly IPgmqClient _pgmq;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PgmqConsumerService> _logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PGMQ Consumer started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var message = await _pgmq.PopAsync<CommandEnvelope>(
                    QueueNames.Commands, stoppingToken);

                if (message is null)
                {
                    // No messages, wait before polling again
                    await Task.Delay(TimeSpan.FromMilliseconds(100), stoppingToken);
                    continue;
                }

                using var scope = _scopeFactory.CreateScope();
                await HandleMessageAsync(scope.ServiceProvider, message, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    private async Task HandleMessageAsync(
        IServiceProvider services,
        PgmqMessage<CommandEnvelope> message,
        CancellationToken ct)
    {
        var envelope = message.Payload;
        _logger.LogInformation("Processing command {CommandType} ({CommandId})",
            envelope.CommandType, envelope.CommandId);

        // Resolve handler based on command type
        var handler = ResolveHandler(services, envelope.CommandType);
        await handler.HandleAsync(envelope, ct);

        _logger.LogInformation("Command {CommandId} processed successfully",
            envelope.CommandId);
    }

    private ICommandHandler ResolveHandler(IServiceProvider services, string commandType)
    {
        // Use a registry or convention-based resolution
        return commandType switch
        {
            "AccountServicing.Application.Commands.CreateAccountCommand" =>
                services.GetRequiredService<CreateAccountMessageHandler>(),
            "AccountServicing.Application.Commands.PostTransactionCommand" =>
                services.GetRequiredService<PostTransactionMessageHandler>(),
            _ => throw new InvalidOperationException($"No handler for {commandType}")
        };
    }
}
```

---

## 9. API Layer

### 9.1 Command API Pattern

```csharp
namespace NGCP.Api.Endpoints.AccountServicing;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/account-servicing/accounts")
            .WithTags("Account Servicing - Accounts")
            .WithOpenApi();

        // Commands (async via PGMQ)
        group.MapPost("/", CreateAccountAsync)
            .WithName("CreateAccount")
            .Produces<CommandAcceptedResponse>(StatusCodes.Status202Accepted)
            .ProducesValidationProblem();

        group.MapPost("/{id}/transactions", PostTransactionAsync)
            .WithName("PostTransaction")
            .Produces<CommandAcceptedResponse>(StatusCodes.Status202Accepted);

        // Queries (sync)
        group.MapGet("/", GetAccountsAsync)
            .WithName("GetAccounts")
            .Produces<PagedResult<AccountResponse>>();

        group.MapGet("/{id}", GetAccountAsync)
            .WithName("GetAccount")
            .Produces<AccountResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{id}/forecast", ForecastAccountAsync)
            .WithName("ForecastAccount")
            .Produces<ForecastResponse>();
    }

    /// <summary>
    /// Validates, enqueues command, returns 202 Accepted.
    /// </summary>
    private static async Task<IResult> CreateAccountAsync(
        CreateAccountRequest request,
        IValidator<CreateAccountRequest> validator,
        IPgmqClient pgmq,
        HttpContext http,
        CancellationToken ct)
    {
        // Validate
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        // Create command
        var command = new CreateAccountCommand
        {
            AccountTypeCode = request.AccountTypeCode,
            CustomerId = request.CustomerId,
            Properties = request.Properties
        };

        // Wrap in envelope
        var envelope = CommandEnvelope.Create(
            command,
            correlationId: http.TraceIdentifier,
            userId: http.User.Identity?.Name ?? "anonymous");

        // Enqueue to PGMQ
        var messageId = await pgmq.SendAsync(QueueNames.Commands, envelope, ct);

        // Return 202 with command ID for polling
        return Results.Accepted(
            uri: $"/api/commands/{envelope.CommandId}/status",
            value: new CommandAcceptedResponse
            {
                CommandId = envelope.CommandId,
                MessageId = messageId,
                Status = "Accepted"
            });
    }

    /// <summary>
    /// Query API - synchronous read from projections.
    /// </summary>
    private static async Task<IResult> GetAccountsAsync(
        [AsParameters] GetAccountsQuery query,
        IAccountService accountService,
        CancellationToken ct)
    {
        var result = await accountService.GetAccountsAsync(query, ct);
        return Results.Ok(result);
    }
}

public record CommandAcceptedResponse
{
    public Guid CommandId { get; init; }
    public long MessageId { get; init; }
    public string Status { get; init; } = "Accepted";
}
```

### 9.2 Validation

```csharp
namespace NGCP.Api.Validation;

public class CreateAccountValidator : AbstractValidator<CreateAccountRequest>
{
    public CreateAccountValidator(IProductService productService)
    {
        RuleFor(x => x.AccountTypeCode)
            .NotEmpty()
            .MustAsync(async (code, ct) =>
                await productService.ExistsAsync(code, ct))
            .WithMessage("Account type not found");

        RuleFor(x => x.CustomerId)
            .NotEmpty();

        RuleFor(x => x.StartDate)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .When(x => x.StartDate.HasValue);
    }
}
```

---

## 10. Docker Configuration

### 10.1 Dockerfile (Production)

```dockerfile
# ── Build Stage ──────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY *.sln .
COPY Directory.Build.props .
COPY Directory.Packages.props .
COPY src/Shared/**/*.csproj src/Shared/
COPY src/BoundedContexts/**/*.csproj src/BoundedContexts/
COPY src/Host/**/*.csproj src/Host/

# Restore dependencies
RUN dotnet restore src/Host/NGCP.Host/NGCP.Host.csproj

# Copy source code
COPY src/ src/
COPY config/ config/

# Build and publish
RUN dotnet publish src/Host/NGCP.Host/NGCP.Host.csproj \
    -c Release \
    -o /app \
    --no-restore

# ── Runtime Stage ────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Copy published app
COPY --from=build /app .
COPY --from=build /src/config ./config

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Default to all roles (override with --role or NGCP_ROLE)
ENV NGCP_ROLE=all
EXPOSE 8080

ENTRYPOINT ["dotnet", "NGCP.Host.dll"]
```

### 10.2 Docker Compose (Production-Like)

```yaml
# docker/docker-compose.yml
version: '3.8'

services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: ngcp
      POSTGRES_USER: ngcp
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:-ngcp_dev_password}
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ./init-pgmq.sql:/docker-entrypoint-initdb.d/init-pgmq.sql
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U ngcp -d ngcp"]
      interval: 10s
      timeout: 5s
      retries: 5

  # API Role - handles HTTP commands and queries
  ngcp-api:
    build:
      context: ..
      dockerfile: docker/Dockerfile
    command: ["--role", "api"]
    ports:
      - "5000:8080"
    environment:
      - ConnectionStrings__postgres=Host=postgres;Database=ngcp;Username=ngcp;Password=${POSTGRES_PASSWORD:-ngcp_dev_password}
      - ASPNETCORE_ENVIRONMENT=Production
    depends_on:
      postgres:
        condition: service_healthy
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 10s
      retries: 3

  # Worker Role - processes PGMQ messages and scheduled tasks
  ngcp-worker:
    build:
      context: ..
      dockerfile: docker/Dockerfile
    command: ["--role", "worker"]
    environment:
      - ConnectionStrings__postgres=Host=postgres;Database=ngcp;Username=ngcp;Password=${POSTGRES_PASSWORD:-ngcp_dev_password}
      - ASPNETCORE_ENVIRONMENT=Production
    depends_on:
      postgres:
        condition: service_healthy
    deploy:
      replicas: 2  # Scale workers independently

  # UI Role - Admin interface
  ngcp-ui:
    build:
      context: ..
      dockerfile: docker/Dockerfile
    command: ["--role", "ui"]
    ports:
      - "5001:8080"
    environment:
      - ConnectionStrings__postgres=Host=postgres;Database=ngcp;Username=ngcp;Password=${POSTGRES_PASSWORD:-ngcp_dev_password}
      - ASPNETCORE_ENVIRONMENT=Production
      - ApiBaseUrl=http://ngcp-api:8080
    depends_on:
      - ngcp-api

volumes:
  postgres_data:
```

### 10.3 PGMQ Initialization Script

```sql
-- docker/init-pgmq.sql
-- Install PGMQ extension
CREATE EXTENSION IF NOT EXISTS pgmq;

-- Create queues
SELECT pgmq.create('ngcp_commands');
SELECT pgmq.create('ngcp_events');
SELECT pgmq.create('ngcp_dlq');

-- Per-BC queues (optional)
SELECT pgmq.create('ngcp_account_servicing_commands');
SELECT pgmq.create('ngcp_customer_commands');
SELECT pgmq.create('ngcp_payments_commands');
```

---

## 11. .NET Aspire Configuration

### 11.1 AppHost/Program.cs

```csharp
// src/Host/NGCP.AppHost/Program.cs
var builder = DistributedApplication.CreateBuilder(args);

// ── PostgreSQL with PGMQ ────────────────────────────────────────────
var postgres = builder.AddPostgres("postgres")
    .WithImage("pgvector/pgvector", "pg16")  // Includes pgmq
    .WithPgAdmin()
    .WithDataVolume()
    .AddDatabase("ngcp");

// Execute PGMQ setup after PostgreSQL starts
postgres.WithInitBindMount("./init-scripts");

// ── NGCP Host (All Roles for Development) ───────────────────────────
var ngcp = builder.AddProject<Projects.NGCP_Host>("ngcp")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WithEnvironment("NGCP_ROLE", "all")
    .WithExternalHttpEndpoints();

// ── Dashboard Configuration ─────────────────────────────────────────
builder.Build().Run();
```

### 11.2 ServiceDefaults/Extensions.cs

```csharp
// src/Shared/NGCP.ServiceDefaults/Extensions.cs
namespace NGCP.ServiceDefaults;

public static class Extensions
{
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        builder.ConfigureOpenTelemetry();
        builder.AddDefaultHealthChecks();
        builder.Services.AddServiceDiscovery();
        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        });

        return builder;
    }

    public static IHostApplicationBuilder ConfigureOpenTelemetry(this IHostApplicationBuilder builder)
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddNpgsql();
            });

        builder.AddOpenTelemetryExporters();
        return builder;
    }

    private static IHostApplicationBuilder AddDefaultHealthChecks(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }
}
```

### 11.3 Integration Test Fixture

```csharp
// tests/Integration/NGCP.Integration.Tests/Fixtures/AspireAppHostFixture.cs
namespace NGCP.Integration.Tests.Fixtures;

public class AspireAppHostFixture : IAsyncLifetime
{
    private DistributedApplication? _app;
    public HttpClient HttpClient { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.NGCP_AppHost>();

        appHost.Services.ConfigureHttpClientDefaults(builder =>
        {
            builder.AddStandardResilienceHandler();
        });

        _app = await appHost.BuildAsync();
        await _app.StartAsync();

        HttpClient = _app.CreateHttpClient("ngcp");
    }

    public async Task DisposeAsync()
    {
        if (_app is not null)
            await _app.DisposeAsync();
    }
}

// Usage in tests
public class AccountApiTests : IClassFixture<AspireAppHostFixture>
{
    private readonly HttpClient _client;

    public AccountApiTests(AspireAppHostFixture fixture)
    {
        _client = fixture.HttpClient;
    }

    [Fact]
    public async Task CreateAccount_ValidRequest_Returns202Accepted()
    {
        // Arrange
        var request = new
        {
            AccountTypeCode = "SAVINGS_ACCOUNT",
            CustomerId = "CUST001",
            StartDate = DateOnly.FromDateTime(DateTime.Today)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/account-servicing/accounts", request);

        // Assert
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CommandAcceptedResponse>();
        Assert.NotEqual(Guid.Empty, result!.CommandId);
    }
}
```

---

## 12. Solution File & Build Configuration

### 12.1 Directory.Build.props

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
  </PropertyGroup>

  <PropertyGroup>
    <Company>NGCP</Company>
    <Product>Next-Generation Core Platform</Product>
    <Copyright>Copyright 2026</Copyright>
  </PropertyGroup>

  <!-- Aspire service defaults for all projects -->
  <ItemGroup Condition="'$(IsAspireHost)' != 'true' AND '$(IsTestProject)' != 'true'">
    <ProjectReference Include="$(SolutionDir)src\Shared\NGCP.ServiceDefaults\NGCP.ServiceDefaults.csproj" />
  </ItemGroup>
</Project>
```

### 12.2 Directory.Packages.props (Central Package Management)

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>

  <ItemGroup>
    <!-- .NET Aspire -->
    <PackageVersion Include="Aspire.Hosting" Version="10.0.0" />
    <PackageVersion Include="Aspire.Hosting.PostgreSQL" Version="10.0.0" />
    <PackageVersion Include="Aspire.Hosting.Testing" Version="10.0.0" />

    <!-- Persistence -->
    <PackageVersion Include="Marten" Version="7.0.0" />
    <PackageVersion Include="Wolverine" Version="3.0.0" />
    <PackageVersion Include="Wolverine.Marten" Version="3.0.0" />
    <PackageVersion Include="Npgsql" Version="10.0.0" />

    <!-- Expression Engine -->
    <PackageVersion Include="Flee" Version="2.0.0" />

    <!-- Serialization -->
    <PackageVersion Include="YamlDotNet" Version="15.0.0" />

    <!-- Validation -->
    <PackageVersion Include="FluentValidation" Version="11.0.0" />
    <PackageVersion Include="FluentValidation.DependencyInjectionExtensions" Version="11.0.0" />

    <!-- API -->
    <PackageVersion Include="Swashbuckle.AspNetCore" Version="7.0.0" />

    <!-- Testing -->
    <PackageVersion Include="xunit" Version="2.9.0" />
    <PackageVersion Include="xunit.runner.visualstudio" Version="2.8.0" />
    <PackageVersion Include="NSubstitute" Version="5.0.0" />
    <PackageVersion Include="FluentAssertions" Version="7.0.0" />
    <PackageVersion Include="NetArchTest.Rules" Version="1.3.0" />
    <PackageVersion Include="Microsoft.NET.Test.Sdk" Version="17.0.0" />

    <!-- OpenTelemetry -->
    <PackageVersion Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.9.0" />
    <PackageVersion Include="OpenTelemetry.Extensions.Hosting" Version="1.9.0" />
    <PackageVersion Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.9.0" />
    <PackageVersion Include="OpenTelemetry.Instrumentation.Http" Version="1.9.0" />
    <PackageVersion Include="Npgsql.OpenTelemetry" Version="10.0.0" />
  </ItemGroup>
</Project>
```

### 12.3 global.json

```json
{
  "sdk": {
    "version": "10.0.100",
    "rollForward": "latestMinor"
  }
}
```

---

## 13. Verification Checklist

### 13.1 Build Verification

```bash
# Solution builds without errors
dotnet build NGCP.sln

# All tests pass
dotnet test NGCP.sln

# Can publish single executable
dotnet publish src/Host/NGCP.Host -c Release -o ./publish
```

### 13.2 Role Verification

```bash
# API role starts and serves endpoints
./publish/NGCP.Host --role api
# Verify: http://localhost:5000/swagger

# Worker role starts and processes messages
./publish/NGCP.Host --role worker
# Verify: Logs show "PGMQ Consumer started"

# UI role starts and serves pages
./publish/NGCP.Host --role ui
# Verify: http://localhost:5000/Accounts

# All-in-one mode
./publish/NGCP.Host --role all
# Verify: API, Worker, UI all functioning
```

### 13.3 Docker Verification

```bash
# Build image
docker build -f docker/Dockerfile -t ngcp:latest .

# Run with different roles
docker run -e NGCP_ROLE=api -p 5000:8080 ngcp:latest
docker run -e NGCP_ROLE=worker ngcp:latest
docker run -e NGCP_ROLE=ui -p 5001:8080 ngcp:latest

# Docker Compose full stack
cd docker && docker compose up
```

### 13.4 Aspire Verification

```bash
# Start development stack
dotnet run --project src/Host/NGCP.AppHost

# Verify:
# - Aspire dashboard at https://localhost:15888
# - PostgreSQL running
# - NGCP application running with all roles
# - Health checks passing
```

### 13.5 Architecture Verification

```bash
# Run architecture tests
dotnet test tests/Architecture/NGCP.Architecture.Tests

# Verify:
# - Domain has no infrastructure dependencies
# - BCs don't cross-reference domains
# - Contracts only reference SharedKernel
```

---

## 14. Summary

This solution structure provides:

1. **Multi-Bounded-Context Support**: Clean separation of AccountServicing, Customer, Payments BCs
2. **Single Executable**: One deployable artifact (`NGCP.Host`) that runs different roles
3. **Role Isolation**: API, Worker, and UI can scale independently in production
4. **Development Simplicity**: `--role all` runs everything in one process
5. **PGMQ Integration**: PostgreSQL-based messaging without additional infrastructure
6. **Clean Architecture**: Domain projects have no external dependencies
7. **BC Communication**: Via integration events (PGMQ) and shared contracts
8. **Module Composition**: Each BC provides a module for DI registration
9. **Aspire Integration**: Built-in orchestration, observability, and testing support
10. **Docker Ready**: Multi-stage builds with role selection via CLI or environment
11. **Architecture Enforcement**: Tests ensure dependency rules are followed

---

*Document Version: 2.0.0*
*Last Updated: 2026-02-03*
