# Architecture Decision Record (ADR) - Core Platform

> **Status**: APPROVED
> **Date**: 2026-02-03
> **Version**: 4.0.0
> **Decision**: C#/.NET with Flee, Razor Pages + Tailwind CSS

## 1. Executive Summary

The platform will be built as a **Single-Tenant Modular Monolith** using the **.NET technology stack**:

| Component | Technology |
|-----------|------------|
| **Language** | C# 12+ (.NET 9) |
| **Web Framework** | ASP.NET Core Minimal APIs |
| **Cloud-Native** | .NET Aspire |
| **Event Store** | Marten (PostgreSQL) |
| **CQRS/Messaging** | Wolverine |
| **Expression Engine** | Flee |
| **Database** | PostgreSQL |
| **Message Broker** | Kafka |
| **UI** | Razor Pages + Partial Views + Tailwind CSS |
| **Real-Time** | SignalR (optional, for notifications) |

The platform prioritizes **Runtime Flexibility** for product definition using **Flee** for expression evaluation, while maintaining **Strong Consistency** for financial ledgers within bounded contexts.

---

## 2. Core Architecture

### 2.1 Deployment & Tenancy
*   **Style**: **Modular Monolith**. Codebase is structured as separate modules but deployed as a single executable artifact.
    *   *Rationale*: Avoids premature distributed system complexity. Enables compile-time boundaries. Supports future extraction to microservices ("Strangler Fig") if scale demands.
*   **Tenancy**: **Single-Tenant**. One deployment per bank/client.
    *   *Rationale*: Simplifies security (no risk of cross-tenant data leaks) and operations.
*   **Infrastructure**: Containerized (Docker) on **OpenShift / Kubernetes**.

### 2.2 Domain Design (The "Knowledge Level")
*   **Product Definition**: **Configuration over Code**. Products are defined in JSON/YAML versioned schemas.
*   **Expression Engine**: **Flee** (Fast Lightweight Expression Evaluator).
    *   Formulas and calculations stored as strings in product configuration.
    *   Compiled to IL at runtime for fast repeated execution.
    *   Custom banking functions registered via `Imports.AddType()`.
    *   *Rationale*: Performance of compiled IL + flexibility of configurable expressions.
*   **Versioning**: **Strict Versioning**.
    *   Product V1 applies to Account A. Product V2 applies to *new* Account B.
    *   Account A stays on V1 logic unless explicitly migrated via a migration script.
    *   *Rationale*: Immutable contracts. Prevents retroactive rule changes breaking history.
*   **Composition**: **Traits/Aspects** over Inheritance. Products are composed of capability blocks (e.g., `InterestBearing`, `OverdraftAllowed`).

### 2.3 Concurrency & Consistency
*   **Intra-Context**: **Strong ACID** with **Pessimistic Locking**.
    *   Critical financial operations (Post Transaction, Update Balance) lock the account row.
    *   *Rationale*: Prevents race conditions (double spend) at the database level.
*   **Inter-Context**: **Eventual Consistency**.
    *   Cross-boundary flows (e.g., Transfer Account A -> Account B) managed by **Process Managers**.
    *   Failures handled via **Retry Queues** -> **Dead Letter Queues (DLQ)** -> Human Intervention.

---

## 3. Technology Stack

### 3.1 Backend
*   **Language**: **C# 12+** (Targeting .NET 9, LTS with .NET 10 in Nov 2025)
*   **Framework**: **ASP.NET Core Minimal APIs** + **.NET Aspire** (orchestration)
*   **Async Runtime**: **async/await** with Task/ValueTask
*   **DI Container**: Built-in .NET DI

### 3.2 Persistence (The "Critter Stack")

**Marten** provides:
- Document database on PostgreSQL (JSONB)
- Full event sourcing with projections
- Snapshots for aggregate state
- Stream subscriptions for real-time updates

**Wolverine** provides:
- Local command/query handling (MediatR alternative)
- Asynchronous messaging with multiple transports (Kafka)
- Transactional outbox pattern (built-in)
- Saga/workflow orchestration
- Source generator optimization (no reflection)

*   **Database**: **PostgreSQL 16+**
*   **Source of Truth**: **Snapshot (Current Balance)** with full event history.
*   **Event Sourcing**: **Hybrid** via Marten.
    *   All domain events recorded for audit/history.
    *   Snapshots used for operational state.
*   **Messaging**:
    *   **Events (Pub/Sub)**: **Kafka** via Wolverine transport
    *   **Commands**: **Wolverine** local or durable messaging

### 3.3 User Interface (Back Office)
*   **Tech**: **Server-Side Rendering (SSR)** with **Razor Pages + Partial Views**
*   **Styling**: **Tailwind CSS** (utility-first CSS framework)
*   **Real-Time**: **SignalR** for notifications and live updates (optional)
*   **Interactivity**: Vanilla JavaScript or **Alpine.js** for simple interactions
*   **Architecture**: **No BFF** (Backend for Frontend). The Modular Monolith serves HTML directly.
    *   *Rationale*: Maximum LLM code generation support, simple architecture, fast development.
*   **Public API**: **REST (JSON)** for external integrations only.

### 3.4 Why Razor Pages + Partial Views (Not HTMX or Blazor)

| Criterion | Razor Pages + Partials | HTMX | Blazor Server |
|-----------|----------------------|------|---------------|
| **LLM Training Data** | Excellent (decades of examples) | Limited (newer, niche combo) | Good (growing) |
| **Complexity** | Low | Low | Medium |
| **JavaScript Required** | Minimal (fetch API) | Yes (htmx.js) | No |
| **Real-Time** | Add SignalR | Add SignalR | Built-in |
| **Connection Model** | Stateless HTTP | Stateless HTTP | Persistent WebSocket |
| **Infrastructure** | Simple | Simple | Complex (sticky sessions) |

**Decision**: Razor Pages + Partial Views provides the best LLM assistance and simplest architecture for CRUD-heavy back-office screens.

---

## 4. User Interface: Razor Pages + Partial Views

### 4.1 Project Structure

```
src/NGCP.Web/
├── Pages/
│   ├── Accounts/
│   │   ├── Index.cshtml              # Account list page
│   │   ├── Index.cshtml.cs           # PageModel
│   │   ├── Details.cshtml            # Account details
│   │   ├── _AccountListPartial.cshtml    # Partial for AJAX refresh
│   │   ├── _AccountRowPartial.cshtml     # Single row partial
│   │   └── _TransactionTablePartial.cshtml
│   ├── Products/
│   │   ├── Index.cshtml
│   │   └── Edit.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml            # Main layout with Tailwind
│   │   ├── _Pagination.cshtml        # Reusable pagination
│   │   ├── _Toast.cshtml             # Toast notifications
│   │   └── _Modal.cshtml             # Modal dialog template
│   └── _ViewImports.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css                  # Tailwind directives
│   └── js/
│       └── app.js                    # Minimal vanilla JS
└── tailwind.config.js
```

### 4.2 Layout with Tailwind CSS

**Pages/Shared/_Layout.cshtml:**
```html
<!DOCTYPE html>
<html lang="en" class="h-full bg-gray-50">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - Core Banking Platform</title>
    <link href="~/css/site.css" rel="stylesheet" />
</head>
<body class="h-full">
    <div class="min-h-full">
        <!-- Navigation -->
        <nav class="bg-slate-800">
            <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
                <div class="flex h-16 items-center justify-between">
                    <div class="flex items-center">
                        <span class="text-white font-bold text-xl">NGCP</span>
                        <div class="ml-10 flex items-baseline space-x-4">
                            <a href="/Accounts" class="text-gray-300 hover:bg-slate-700 hover:text-white rounded-md px-3 py-2 text-sm font-medium">Accounts</a>
                            <a href="/Products" class="text-gray-300 hover:bg-slate-700 hover:text-white rounded-md px-3 py-2 text-sm font-medium">Products</a>
                            <a href="/Transactions" class="text-gray-300 hover:bg-slate-700 hover:text-white rounded-md px-3 py-2 text-sm font-medium">Transactions</a>
                            <a href="/Reports" class="text-gray-300 hover:bg-slate-700 hover:text-white rounded-md px-3 py-2 text-sm font-medium">Reports</a>
                        </div>
                    </div>
                    <div class="flex items-center">
                        <span class="text-gray-300 text-sm mr-4">@User.Identity?.Name</span>
                        <a href="/Account/Logout" class="text-gray-300 hover:text-white text-sm">Sign out</a>
                    </div>
                </div>
            </div>
        </nav>

        <!-- Page Header -->
        <header class="bg-white shadow">
            <div class="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
                <h1 class="text-3xl font-bold tracking-tight text-gray-900">
                    @ViewData["Title"]
                </h1>
            </div>
        </header>

        <!-- Main Content -->
        <main>
            <div class="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
                @RenderBody()
            </div>
        </main>
    </div>

    <!-- Toast Container for Notifications -->
    <div id="toast-container" class="fixed top-4 right-4 z-50 space-y-2"></div>

    <script src="~/js/app.js"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

### 4.3 Account List Page with Filtering

**Pages/Accounts/Index.cshtml.cs:**
```csharp
public class IndexModel : PageModel
{
    private readonly IAccountService _accountService;

    public IndexModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public IList<AccountSummary> Accounts { get; set; } = new List<AccountSummary>();

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public int TotalPages { get; set; }

    public async Task OnGetAsync()
    {
        var result = await _accountService.GetAccountsAsync(
            status: Status,
            searchTerm: SearchTerm,
            page: PageNumber,
            pageSize: 20);

        Accounts = result.Items;
        TotalPages = result.TotalPages;
    }

    /// <summary>
    /// Handler for AJAX partial refresh - returns only the table body.
    /// </summary>
    public async Task<IActionResult> OnGetFilterAsync()
    {
        await OnGetAsync();
        return Partial("_AccountListPartial", this);
    }
}
```

**Pages/Accounts/Index.cshtml:**
```html
@page
@model NGCP.Web.Pages.Accounts.IndexModel
@{
    ViewData["Title"] = "Accounts";
}

<!-- Filters -->
<div class="mb-6 bg-white rounded-lg shadow p-4">
    <form id="filter-form" class="flex flex-wrap gap-4 items-end">
        <!-- Search -->
        <div class="flex-1 min-w-[200px]">
            <label for="search" class="block text-sm font-medium text-gray-700 mb-1">Search</label>
            <input type="text"
                   id="search"
                   name="SearchTerm"
                   value="@Model.SearchTerm"
                   placeholder="Account number or customer name..."
                   class="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm" />
        </div>

        <!-- Status Filter -->
        <div class="w-48">
            <label for="status" class="block text-sm font-medium text-gray-700 mb-1">Status</label>
            <select id="status"
                    name="Status"
                    class="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm">
                <option value="">All Statuses</option>
                <option value="Active" selected="@(Model.Status == "Active")">Active</option>
                <option value="Dormant" selected="@(Model.Status == "Dormant")">Dormant</option>
                <option value="Closed" selected="@(Model.Status == "Closed")">Closed</option>
                <option value="Suspended" selected="@(Model.Status == "Suspended")">Suspended</option>
            </select>
        </div>

        <!-- Filter Button -->
        <div>
            <button type="button"
                    onclick="filterAccounts()"
                    class="inline-flex items-center rounded-md bg-blue-600 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500">
                <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z" />
                </svg>
                Filter
            </button>
        </div>

        <!-- New Account Button -->
        <div class="ml-auto">
            <a href="/Accounts/Create"
               class="inline-flex items-center rounded-md bg-green-600 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-green-500">
                <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
                </svg>
                New Account
            </a>
        </div>
    </form>
</div>

<!-- Account Table -->
<div class="bg-white rounded-lg shadow overflow-hidden">
    <div id="account-list">
        <partial name="_AccountListPartial" model="Model" />
    </div>
</div>

@section Scripts {
<script>
    async function filterAccounts() {
        const form = document.getElementById('filter-form');
        const params = new URLSearchParams(new FormData(form));

        // Show loading state
        document.getElementById('account-list').classList.add('opacity-50');

        try {
            const response = await fetch(`/Accounts?handler=Filter&${params}`);
            const html = await response.text();
            document.getElementById('account-list').innerHTML = html;

            // Update URL without reload
            history.pushState(null, '', `/Accounts?${params}`);
        } catch (error) {
            showToast('Error loading accounts', 'error');
        } finally {
            document.getElementById('account-list').classList.remove('opacity-50');
        }
    }

    // Filter on Enter key
    document.getElementById('search').addEventListener('keypress', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            filterAccounts();
        }
    });
</script>
}
```

**Pages/Accounts/_AccountListPartial.cshtml:**
```html
@model NGCP.Web.Pages.Accounts.IndexModel

<table class="min-w-full divide-y divide-gray-200">
    <thead class="bg-gray-50">
        <tr>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Account Number
            </th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Customer
            </th>
            <th scope="col" class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Product
            </th>
            <th scope="col" class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                Balance
            </th>
            <th scope="col" class="px-6 py-3 text-center text-xs font-medium text-gray-500 uppercase tracking-wider">
                Status
            </th>
            <th scope="col" class="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                Actions
            </th>
        </tr>
    </thead>
    <tbody class="bg-white divide-y divide-gray-200">
        @foreach (var account in Model.Accounts)
        {
            <partial name="_AccountRowPartial" model="account" />
        }

        @if (!Model.Accounts.Any())
        {
            <tr>
                <td colspan="6" class="px-6 py-12 text-center text-gray-500">
                    <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.172 16.172a4 4 0 015.656 0M9 10h.01M15 10h.01M12 12h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                    <p class="mt-2 text-sm">No accounts found matching your criteria.</p>
                </td>
            </tr>
        }
    </tbody>
</table>

<!-- Pagination -->
@if (Model.TotalPages > 1)
{
    <div class="bg-white px-4 py-3 flex items-center justify-between border-t border-gray-200 sm:px-6">
        <div class="flex-1 flex justify-between sm:hidden">
            @if (Model.PageNumber > 1)
            {
                <a href="/Accounts?PageNumber=@(Model.PageNumber - 1)&Status=@Model.Status&SearchTerm=@Model.SearchTerm"
                   class="relative inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50">
                    Previous
                </a>
            }
            @if (Model.PageNumber < Model.TotalPages)
            {
                <a href="/Accounts?PageNumber=@(Model.PageNumber + 1)&Status=@Model.Status&SearchTerm=@Model.SearchTerm"
                   class="ml-3 relative inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50">
                    Next
                </a>
            }
        </div>
        <div class="hidden sm:flex-1 sm:flex sm:items-center sm:justify-between">
            <div>
                <p class="text-sm text-gray-700">
                    Page <span class="font-medium">@Model.PageNumber</span> of <span class="font-medium">@Model.TotalPages</span>
                </p>
            </div>
            <div>
                <nav class="relative z-0 inline-flex rounded-md shadow-sm -space-x-px">
                    @for (int i = 1; i <= Model.TotalPages && i <= 5; i++)
                    {
                        var isActive = i == Model.PageNumber;
                        <a href="/Accounts?PageNumber=@i&Status=@Model.Status&SearchTerm=@Model.SearchTerm"
                           class="@(isActive ? "z-10 bg-blue-50 border-blue-500 text-blue-600" : "bg-white border-gray-300 text-gray-500 hover:bg-gray-50") relative inline-flex items-center px-4 py-2 border text-sm font-medium">
                            @i
                        </a>
                    }
                </nav>
            </div>
        </div>
    </div>
}
```

**Pages/Accounts/_AccountRowPartial.cshtml:**
```html
@model NGCP.Web.Models.AccountSummary

<tr class="hover:bg-gray-50 transition-colors">
    <td class="px-6 py-4 whitespace-nowrap">
        <a href="/Accounts/Details/@Model.Id" class="text-blue-600 hover:text-blue-900 font-medium">
            @Model.AccountNumber
        </a>
    </td>
    <td class="px-6 py-4 whitespace-nowrap">
        <div class="text-sm font-medium text-gray-900">@Model.CustomerName</div>
        <div class="text-sm text-gray-500">@Model.CustomerId</div>
    </td>
    <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
        @Model.ProductName
    </td>
    <td class="px-6 py-4 whitespace-nowrap text-right">
        <span class="text-sm font-medium @(Model.Balance >= 0 ? "text-gray-900" : "text-red-600")">
            @Model.Balance.ToString("C")
        </span>
    </td>
    <td class="px-6 py-4 whitespace-nowrap text-center">
        @{
            var statusColor = Model.Status switch
            {
                "Active" => "bg-green-100 text-green-800",
                "Dormant" => "bg-yellow-100 text-yellow-800",
                "Suspended" => "bg-red-100 text-red-800",
                "Closed" => "bg-gray-100 text-gray-800",
                _ => "bg-gray-100 text-gray-800"
            };
        }
        <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium @statusColor">
            @Model.Status
        </span>
    </td>
    <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
        <a href="/Accounts/Details/@Model.Id" class="text-blue-600 hover:text-blue-900 mr-3">View</a>
        <a href="/Accounts/Edit/@Model.Id" class="text-gray-600 hover:text-gray-900">Edit</a>
    </td>
</tr>
```

### 4.4 Minimal JavaScript Utilities

**wwwroot/js/app.js:**
```javascript
// Toast notification system
function showToast(message, type = 'info') {
    const container = document.getElementById('toast-container');
    const colors = {
        success: 'bg-green-500',
        error: 'bg-red-500',
        warning: 'bg-yellow-500',
        info: 'bg-blue-500'
    };

    const toast = document.createElement('div');
    toast.className = `${colors[type]} text-white px-6 py-3 rounded-lg shadow-lg transform transition-all duration-300 translate-x-full`;
    toast.innerHTML = `
        <div class="flex items-center">
            <span>${message}</span>
            <button onclick="this.parentElement.parentElement.remove()" class="ml-4 text-white hover:text-gray-200">
                <svg class="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                    <path fill-rule="evenodd" d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z" clip-rule="evenodd"/>
                </svg>
            </button>
        </div>
    `;

    container.appendChild(toast);

    // Animate in
    requestAnimationFrame(() => {
        toast.classList.remove('translate-x-full');
    });

    // Auto remove after 5 seconds
    setTimeout(() => {
        toast.classList.add('translate-x-full');
        setTimeout(() => toast.remove(), 300);
    }, 5000);
}

// Confirm dialog for destructive actions
async function confirmAction(message) {
    return new Promise((resolve) => {
        if (confirm(message)) {
            resolve(true);
        } else {
            resolve(false);
        }
    });
}

// Form submission with fetch (for AJAX forms)
async function submitForm(form, targetSelector = null) {
    const formData = new FormData(form);
    const url = form.action;
    const method = form.method || 'POST';

    try {
        const response = await fetch(url, {
            method: method,
            body: formData,
            headers: {
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
            }
        });

        if (response.ok) {
            if (targetSelector) {
                const html = await response.text();
                document.querySelector(targetSelector).innerHTML = html;
            }
            return { success: true, response };
        } else {
            throw new Error('Request failed');
        }
    } catch (error) {
        showToast('An error occurred. Please try again.', 'error');
        return { success: false, error };
    }
}
```

### 4.5 SignalR for Real-Time Notifications (Optional)

**Hubs/NotificationHub.cs:**
```csharp
public class NotificationHub : Hub
{
    public async Task SubscribeToAccount(Guid accountId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"account-{accountId}");
    }

    public async Task UnsubscribeFromAccount(Guid accountId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"account-{accountId}");
    }
}
```

**Usage in Event Handler (Wolverine):**
```csharp
public class NotifyOnTransactionPosted
{
    public static async Task Handle(
        TransactionPosted @event,
        IHubContext<NotificationHub> hubContext)
    {
        await hubContext.Clients
            .Group($"account-{@event.AccountId}")
            .SendAsync("TransactionPosted", new
            {
                @event.TransactionId,
                @event.Amount,
                @event.NewBalance,
                Timestamp = DateTime.UtcNow
            });
    }
}
```

**Client-Side SignalR Connection:**
```javascript
// Only on pages that need real-time updates
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/notifications")
    .withAutomaticReconnect()
    .build();

connection.on("TransactionPosted", (data) => {
    showToast(`Transaction posted: ${data.amount.toFixed(2)}`, 'success');
    // Optionally refresh the transaction list
    refreshTransactions();
});

connection.start().then(() => {
    // Subscribe to current account
    const accountId = document.getElementById('account-id')?.value;
    if (accountId) {
        connection.invoke("SubscribeToAccount", accountId);
    }
});
```

### 4.6 Tailwind CSS Configuration

**tailwind.config.js:**
```javascript
/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    './Pages/**/*.cshtml',
    './Views/**/*.cshtml',
    './wwwroot/js/**/*.js'
  ],
  theme: {
    extend: {
      colors: {
        // Custom banking brand colors
        'bank-primary': '#1e3a5f',
        'bank-secondary': '#3d5a80',
        'bank-accent': '#ee6c4d',
      },
    },
  },
  plugins: [
    require('@tailwindcss/forms'),
  ],
}
```

**wwwroot/css/site.css:**
```css
@tailwind base;
@tailwind components;
@tailwind utilities;

@layer components {
  /* Custom button styles */
  .btn-primary {
    @apply inline-flex items-center rounded-md bg-blue-600 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2;
  }

  .btn-secondary {
    @apply inline-flex items-center rounded-md bg-white px-4 py-2 text-sm font-semibold text-gray-900 shadow-sm ring-1 ring-inset ring-gray-300 hover:bg-gray-50;
  }

  .btn-danger {
    @apply inline-flex items-center rounded-md bg-red-600 px-4 py-2 text-sm font-semibold text-white shadow-sm hover:bg-red-500 focus:outline-none focus:ring-2 focus:ring-red-500;
  }

  /* Form input styles */
  .form-input {
    @apply block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-500 focus:ring-blue-500 sm:text-sm;
  }

  .form-label {
    @apply block text-sm font-medium text-gray-700 mb-1;
  }

  /* Card styles */
  .card {
    @apply bg-white rounded-lg shadow overflow-hidden;
  }

  .card-header {
    @apply px-4 py-5 sm:px-6 border-b border-gray-200;
  }

  .card-body {
    @apply px-4 py-5 sm:p-6;
  }
}
```

---

## 5. Expression Engine: Flee

### 4.1 Overview

**Flee** (Fast Lightweight Expression Evaluator) is used for runtime evaluation of business formulas and calculations defined in product configurations.

- **NuGet Package**: `Flee`
- **License**: LGPL
- **GitHub**: https://github.com/mparlak/Flee

### 4.2 Why Flee

| Criterion | Flee | DynamicExpresso | Roslyn Scripting |
|-----------|------|-----------------|------------------|
| **Execution Speed** | Fastest (compiles to IL) | Fast (Expression Trees) | Slow startup |
| **Memory Footprint** | Low | Low | High (loads compiler) |
| **Custom Functions** | Yes (static + instance) | Yes (delegates) | Yes (full C#) |
| **Compilation** | Once, reuse many times | Once, reuse | Once, reuse |
| **Complexity** | Simple expressions | Simple expressions | Full C# language |
| **Startup Time** | Instant | Instant | 2-3 seconds |

**Decision**: Flee provides the best balance of performance and simplicity for financial calculations.

### 4.3 Banking Functions Library

Custom banking functions are registered with Flee and available in all expressions:

```csharp
/// <summary>
/// Banking calculation functions available in Flee expressions.
/// All functions are stateless and thread-safe.
/// </summary>
public static class BankingFunctions
{
    /// <summary>
    /// Calculate simple interest: Principal * Rate * Time / DaysInYear
    /// </summary>
    public static decimal SimpleInterest(decimal principal, decimal rate, int days, int daysInYear = 365)
        => principal * rate * days / daysInYear;

    /// <summary>
    /// Calculate compound interest: Principal * (1 + Rate/n)^(n*t) - Principal
    /// </summary>
    public static decimal CompoundInterest(decimal principal, decimal rate, int periods, int compoundingFrequency)
        => principal * (decimal)Math.Pow((double)(1 + rate / compoundingFrequency), compoundingFrequency * periods) - principal;

    /// <summary>
    /// Apply day count convention to a rate calculation.
    /// Conventions: ACT/365, ACT/360, 30/360, ACT/ACT
    /// </summary>
    public static decimal ApplyDayCount(decimal amount, string convention, int days)
        => convention.ToUpperInvariant() switch
        {
            "ACT/365" => amount * days / 365m,
            "ACT/360" => amount * days / 360m,
            "30/360" => amount * days / 360m,
            _ => throw new ArgumentException($"Unknown day count convention: {convention}")
        };

    /// <summary>
    /// Calculate tiered rate based on balance thresholds.
    /// Tiers format: "0:0.01,10000:0.02,50000:0.03" (threshold:rate pairs)
    /// </summary>
    public static decimal TieredRate(decimal balance, string tiers)
    {
        var tierList = tiers.Split(',')
            .Select(t => t.Split(':'))
            .Select(parts => (Threshold: decimal.Parse(parts[0]), Rate: decimal.Parse(parts[1])))
            .OrderByDescending(t => t.Threshold)
            .ToList();

        foreach (var tier in tierList)
        {
            if (balance >= tier.Threshold)
                return tier.Rate;
        }
        return 0m;
    }

    /// <summary>
    /// Round to specified decimal places using banker's rounding.
    /// </summary>
    public static decimal Round(decimal value, int decimals = 2)
        => Math.Round(value, decimals, MidpointRounding.ToEven);

    /// <summary>
    /// Calculate minimum payment for credit products.
    /// </summary>
    public static decimal MinimumPayment(decimal balance, decimal minPaymentPercent, decimal minPaymentFloor)
        => Math.Max(balance * minPaymentPercent, Math.Min(balance, minPaymentFloor));

    /// <summary>
    /// Amortization payment calculation (PMT formula).
    /// </summary>
    public static decimal AmortizationPayment(decimal principal, decimal annualRate, int totalPeriods)
    {
        if (annualRate == 0) return principal / totalPeriods;
        var monthlyRate = annualRate / 12;
        return principal * (monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), totalPeriods))
               / ((decimal)Math.Pow((double)(1 + monthlyRate), totalPeriods) - 1);
    }
}
```

### 4.4 Expression Context Setup

```csharp
public class FleeExpressionEngine : IExpressionEngine
{
    private readonly ExpressionContext _baseContext;

    public FleeExpressionEngine()
    {
        _baseContext = new ExpressionContext();

        // Register banking functions
        _baseContext.Imports.AddType(typeof(BankingFunctions));
        _baseContext.Imports.AddType(typeof(Math));
        _baseContext.Imports.AddType(typeof(Convert));
    }

    /// <summary>
    /// Compile an expression for repeated execution.
    /// </summary>
    public CompiledExpression<T> Compile<T>(string expression, IDictionary<string, Type> variables)
    {
        var context = new ExpressionContext(_baseContext);

        foreach (var (name, type) in variables)
        {
            context.Variables.DefineVariable(name, type);
        }

        var compiled = context.CompileGeneric<T>(expression);
        return new CompiledExpression<T>(compiled, context);
    }

    /// <summary>
    /// Evaluate an expression with provided variable values.
    /// </summary>
    public T Evaluate<T>(CompiledExpression<T> compiled, IDictionary<string, object> values)
    {
        foreach (var (name, value) in values)
        {
            compiled.Context.Variables[name] = value;
        }
        return compiled.Expression.Evaluate();
    }
}

public class CompiledExpression<T>
{
    public IGenericExpression<T> Expression { get; }
    public ExpressionContext Context { get; }

    public CompiledExpression(IGenericExpression<T> expression, ExpressionContext context)
    {
        Expression = expression;
        Context = context;
    }
}
```

### 4.5 Usage in Product Configuration

Product configurations store expressions as strings:

```json
{
  "productId": "HIGH_YIELD_SAVINGS",
  "name": "High Yield Savings Account",
  "interestCalculation": {
    "accrualExpression": "Round(SimpleInterest(balance, TieredRate(balance, tiers), days), 2)",
    "tiers": "0:0.01,10000:0.025,50000:0.035,100000:0.04",
    "dayCountConvention": "ACT/365",
    "compoundingFrequency": "DAILY"
  },
  "fees": {
    "monthlyMaintenance": {
      "expression": "balance < minimumBalance ? monthlyFee : 0",
      "minimumBalance": 1000,
      "monthlyFee": 12.00
    },
    "overdraft": {
      "expression": "balance < 0 ? Round(Abs(balance) * overdraftRate, 2) : 0",
      "overdraftRate": 0.18
    }
  }
}
```

**Runtime Evaluation:**

```csharp
public class InterestAccrualService
{
    private readonly IExpressionEngine _expressionEngine;
    private readonly IProductRepository _products;

    public async Task<decimal> CalculateAccruedInterest(Account account, DateOnly asOfDate)
    {
        var product = await _products.GetAsync(account.ProductId);
        var config = product.InterestCalculation;

        // Compile expression (cached in production)
        var compiled = _expressionEngine.Compile<decimal>(
            config.AccrualExpression,
            new Dictionary<string, Type>
            {
                ["balance"] = typeof(decimal),
                ["tiers"] = typeof(string),
                ["days"] = typeof(int)
            });

        // Evaluate with current values
        var interest = _expressionEngine.Evaluate(compiled, new Dictionary<string, object>
        {
            ["balance"] = account.Balance,
            ["tiers"] = config.Tiers,
            ["days"] = account.DaysSinceLastAccrual
        });

        return interest;
    }
}
```

### 4.6 Expression Caching

Compiled expressions are cached for performance:

```csharp
public class CachedExpressionEngine : IExpressionEngine
{
    private readonly FleeExpressionEngine _engine;
    private readonly ConcurrentDictionary<string, object> _cache = new();

    public CompiledExpression<T> Compile<T>(string expression, IDictionary<string, Type> variables)
    {
        var cacheKey = $"{expression}:{string.Join(",", variables.Select(v => $"{v.Key}={v.Value.Name}"))}";

        return (CompiledExpression<T>)_cache.GetOrAdd(cacheKey, _ =>
            _engine.Compile<T>(expression, variables));
    }
}
```

---

## 6. .NET Aspire Integration

.NET Aspire provides cloud-native development infrastructure:

```csharp
// AppHost/Program.cs
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("ngcp");

var kafka = builder.AddKafka("kafka");

var redis = builder.AddRedis("redis");

var api = builder.AddProject<Projects.NGCP_Api>("api")
    .WithReference(postgres)
    .WithReference(kafka)
    .WithReference(redis);

builder.Build().Run();
```

**Benefits**:
- Single-command local environment startup
- Built-in distributed tracing (OpenTelemetry)
- Automatic health checks
- Service discovery
- Visual Studio/Rider debugging across services
- Dashboard for logs, traces, metrics

---

## 7. Aggregate Handler Workflow (Wolverine + Marten)

```csharp
// Command handler with automatic event sourcing
public static class AccountHandlers
{
    [AggregateHandler]
    public static IEnumerable<object> Handle(
        AccrueInterest command,
        Account account,
        IExpressionEngine expressionEngine)
    {
        var amount = expressionEngine.Evaluate(
            account.Product.InterestExpression,
            new { balance = account.Balance, days = command.Days });

        if (amount > 0)
        {
            yield return new InterestAccrued(
                account.Id,
                amount,
                command.AsOfDate,
                account.Product.InterestRuleId);
        }
    }
}

// Domain Events
public record InterestAccrued(
    Guid AccountId,
    decimal Amount,
    DateOnly AccrualDate,
    string RuleId);

// Aggregate
public class Account
{
    public Guid Id { get; private set; }
    public decimal Balance { get; private set; }
    public Product Product { get; private set; }

    public void Apply(InterestAccrued @event) =>
        Balance += @event.Amount;
}
```

---

## 8. Operational Design

### 7.1 Processing Model
*   **Posting**: **Asynchronous**. User submits transaction -> System accepts (HTTP 202) -> Processed in background -> User notified/polled.
*   **Interest Accrual**: **Real-Time Shadowing**.
    *   Every transaction triggers a recalculation of *accrued* interest (shadow balance).
    *   **End-of-Day (EOD)**: Applies the shadow balance to the real ledger.
*   **Availability**: **24/7**.
    *   EOD is per-account.
    *   Constraint: If EOD fails for Account X, Account X enters "Suspense" mode (new transactions held) until resolved.

### 7.2 Security & Observability
*   **Auth**: **OAuth2 / OIDC** (External IDP).
    *   Platform is agnostic of user management, cares only about Permissions/Scopes.
*   **Secrets**: `env` variables (Local), **HashiCorp Vault** (Prod).
*   **Logs**: **Structured JSON** with correlation IDs.
*   **Tracing**: **OpenTelemetry** (built into .NET Aspire).
*   **Alerting**: **Business Alerts** (e.g., "General Ledger imbalance", "High rate of EOD failures").

---

## 9. Development Strategy

*   **Testing**: **Test Pyramid** (Many Unit, some Integration, few E2E).
*   **Environment**: **Local-First** (.NET Aspire AppHost).
*   **API Specs**: **Code-First** with OpenAPI generation.

### 8.1 Docker Compose (Alternative to Aspire)

```yaml
version: '3.8'
services:
  postgres:
    image: postgres:16
    environment:
      POSTGRES_DB: ngcp
      POSTGRES_USER: dev
      POSTGRES_PASSWORD: dev
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  kafka:
    image: confluentinc/cp-kafka:7.5.0
    environment:
      KAFKA_NODE_ID: 1
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: 'CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT'
      KAFKA_LISTENERS: 'PLAINTEXT://0.0.0.0:9092,CONTROLLER://0.0.0.0:9093'
      KAFKA_ADVERTISED_LISTENERS: 'PLAINTEXT://localhost:9092'
      KAFKA_PROCESS_ROLES: 'broker,controller'
      KAFKA_CONTROLLER_QUORUM_VOTERS: '1@localhost:9093'
      KAFKA_CONTROLLER_LISTENER_NAMES: 'CONTROLLER'
      CLUSTER_ID: 'MkU3OEVBNTcwNTJENDM2Qk'
    ports:
      - "9092:9092"

  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"

volumes:
  postgres_data:
```

---

## 10. Final Technology Stack Summary

| Layer | Technology | Purpose |
|-------|------------|---------|
| **Language** | C# 12+ | Application code |
| **Runtime** | .NET 9 | Execution platform |
| **Web Framework** | ASP.NET Core Minimal APIs | HTTP endpoints |
| **Cloud-Native** | .NET Aspire | Orchestration, observability |
| **Event Store** | Marten | Event sourcing on PostgreSQL |
| **CQRS/Messaging** | Wolverine | Commands, queries, sagas |
| **Expression Engine** | Flee | Runtime formula evaluation |
| **Database** | PostgreSQL 16+ | Persistence |
| **Message Broker** | Kafka | Domain events |
| **Cache** | Redis | Session, frequently accessed data |
| **UI Framework** | Razor Pages + Partial Views | Back-office interface |
| **CSS Framework** | Tailwind CSS | Utility-first styling |
| **Real-Time** | SignalR | Notifications (optional) |
| **Testing** | xUnit, NSubstitute | Unit and integration tests |
| **Build** | dotnet CLI / MSBuild | Build tooling |

---

## 11. Decision Rationale

### Why C#/.NET over Kotlin/JVM

| Factor | Decision Driver |
|--------|-----------------|
| **Event Sourcing** | Marten is mature and production-proven on PostgreSQL |
| **CQRS Framework** | Wolverine provides complete solution with source generators |
| **Cloud-Native Tooling** | .NET Aspire offers integrated observability and orchestration |
| **Expression Evaluation** | Flee compiles to IL for fast execution of financial formulas |
| **Performance** | ASP.NET Core leads in raw throughput benchmarks |
| **Cold Start** | .NET Native AOT provides sub-second startup |
| **Enterprise Trust** | Decades of .NET usage in banking and financial services |
| **Talent Pool** | Larger availability of C#/.NET developers |

### Why Flee over Alternatives

| Factor | Decision Driver |
|--------|-----------------|
| **Performance** | Compiles expressions to IL (fastest execution) |
| **Custom Functions** | Easy registration of banking functions via `Imports.AddType()` |
| **Instance Methods** | Can call methods on domain objects directly |
| **Memory** | Low footprint compared to Roslyn scripting |
| **Startup** | No warm-up delay (unlike Roslyn which loads the compiler) |
| **Simplicity** | Focused on expressions, not full language (appropriate for formulas) |

### Why Razor Pages + Partial Views over HTMX or Blazor

| Factor | Decision Driver |
|--------|-----------------|
| **LLM Code Generation** | Maximum training data available (decades of examples) |
| **Simplicity** | Standard ASP.NET pattern, no additional libraries |
| **Infrastructure** | Stateless HTTP, no persistent connections needed |
| **Learning Curve** | Familiar to any ASP.NET developer |
| **Debugging** | Standard request/response, easy to trace |
| **SEO/Accessibility** | Progressive enhancement, works without JS |

### Why Tailwind CSS

| Factor | Decision Driver |
|--------|-----------------|
| **LLM Training Data** | Extensive examples, well-documented utility classes |
| **Consistency** | Design system via configuration, not custom CSS |
| **Maintainability** | No CSS file bloat, unused styles purged |
| **Rapid Development** | Build UIs without leaving HTML |
| **Customization** | Easily themed via `tailwind.config.js` |

---

## 12. References

### .NET Stack
- [Marten Documentation](https://martendb.io/)
- [Wolverine Framework](https://wolverinefx.net/)
- [.NET Aspire](https://learn.microsoft.com/en-us/dotnet/aspire/)
- [Event Sourcing in .NET Tutorial](https://github.com/oskardudycz/EventSourcing.NetCore)

### Expression Evaluation
- [Flee GitHub](https://github.com/mparlak/Flee)
- [Flee Wiki - Extending](https://github.com/mparlak/Flee/wiki/Extending)
- [Flee Wiki - Variables](https://github.com/mparlak/Flee/wiki/Expression-Variables)

### User Interface
- [ASP.NET Core Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/)
- [Tailwind CSS Documentation](https://tailwindcss.com/docs)
- [SignalR Documentation](https://learn.microsoft.com/en-us/aspnet/core/signalr/)
- [Practical ASP.NET Core Samples](https://github.com/dodyg/practical-aspnetcore)

### Benchmarks & Industry
- [TechEmpower Benchmarks](https://www.techempower.com/benchmarks/)
- [BIAN Framework](https://bian.org/)
- [ISO 20022 Message Catalogue](https://www.iso20022.org/)

---

## Appendix A: Language Comparison (For Reference)

The following comparison was used during the evaluation phase.

### Feature Comparison

| Feature | Kotlin | C# |
|---------|--------|-----|
| **Null Safety** | Built-in, compile-time enforced | Nullable reference types (opt-in) |
| **Type System** | Sealed classes, data classes | Records, sealed types, pattern matching |
| **DSL Support** | Excellent (lambdas with receivers) | Good (fluent APIs, source generators) |
| **Async Model** | Coroutines | async/await |
| **Performance** | ~5M req/sec | ~7M req/sec |
| **Cold Start** | 2-5 seconds | <1 second (Native AOT) |

### Evaluation Scores

| Criterion | Weight | Kotlin | C# |
|-----------|--------|--------|-----|
| Type System | 15% | 9 | 9 |
| DSL Support | 15% | 10 | 7 |
| Null Safety | 10% | 10 | 8 |
| Performance | 15% | 8 | 9 |
| Event Sourcing Ecosystem | 15% | 6 | 10 |
| Cloud-Native Tooling | 10% | 7 | 9 |
| Banking Adoption | 10% | 7 | 9 |
| Developer Availability | 10% | 7 | 9 |
| **Weighted Total** | 100% | **7.9** | **8.7** |

---

*Decision Finalized: 2026-02-03*
*Document Version: 4.0.0*
