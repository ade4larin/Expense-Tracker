# Expense Tracker API

Expense Tracker API is a .NET 10 REST API for manually tracking personal accounts, transactions, category budgets, and savings goals. It records user-entered financial information for visibility and planning; it does not connect to banks, initiate payments, or move real money.

## Features

- Manage bank, cash, and wallet accounts with transaction-driven balances.
- Record income and expenses against categories and accounts.
- Review monthly category budgets and calculated spending totals.
- Track category-based savings goals and calculated progress.
- Explore the API contract through development-only OpenAPI and Swagger UI.
- Persist application data in PostgreSQL.

## Technology

| Technology | Use |
| --- | --- |
| .NET 10 | Runtime and SDK |
| ASP.NET Core minimal APIs | HTTP API and per-entity endpoint groups |
| Entity Framework Core 10 | Persistence and migrations |
| PostgreSQL via Npgsql | Runtime relational database |
| xUnit | Automated test framework |
| Microsoft.AspNetCore.OpenApi | OpenAPI document generation |
| Swashbuckle.AspNetCore.SwaggerUI | Swagger UI only; OpenAPI generation stays built-in |

## Project Structure

```text
ExpenseTracker.Api/
├── classes/                         Domain entities
│   ├── Account.cs                   Financial account and stored balance
│   ├── Budget.cs                    Category limit and period
│   ├── Category.cs                  Transaction/budget/goal category
│   ├── SavingsGoal.cs               Goal target, deadline, and category
│   └── Transaction.cs               Income or expense record
├── endpoints/                       Minimal API maps organized by entity
│   ├── AccountEndpoints.cs           Account CRUD and balance restrictions
│   ├── BudgetEndpoints.cs            Budget CRUD and status calculation
│   ├── CategoryEndpoints.cs          Category CRUD and reference checks
│   ├── SavingsGoalEndpoints.cs       Savings-goal CRUD and progress
│   └── TransactionEndpoints.cs       Transaction CRUD and account balancing
├── Extensions/                      Application configuration extensions
│   ├── ApiResponses.cs               Shared ProblemDetails and response contracts
│   ├── DatabaseExtensions.cs         PostgreSQL registration and dev migrations
│   └── OpenApiExtensions.cs          OpenAPI document and Swagger UI setup
├── Migrations/                      PostgreSQL migration and EF model snapshot
├── Properties/                      Local launch profiles
├── AppDbContext.cs                  EF Core entities, indexes, precision, and relations
├── ExpenseTracker.Api.csproj        API dependencies and target framework
├── ExpenseTracker.Api.http           HTTP client request scratch file
├── Program.cs                       Service registration, middleware, and endpoint maps
├── appsettings.json                 Safe default configuration placeholders
└── appsettings.Development.json     Safe Development configuration placeholders

ExpenseTracker.Tests/
├── AccountTests.cs                  Balance lifecycle and account conflict checks
├── BudgetTests.cs                   Budget and status behavior
├── CategoryTests.cs                 Category CRUD behavior
├── SavingsGoalsTests.cs             Savings goal behavior
├── TransactionTests.cs              Transaction CRUD behavior
└── CustomWebApplicationFactory.cs    InMemory provider replacement for API tests
```

## Prerequisites and Getting Started

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and PostgreSQL. These commands use PowerShell and assume the current directory is `ExpenseTracker.Api`.

Create the local database (use the appropriate PostgreSQL account if it is not `postgres`):

```powershell
psql -U postgres -c "CREATE DATABASE expensetracker;"
```

Set the connection string in user-secrets; replace the example password locally and do not commit it:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=YOUR_LOCAL_PASSWORD"
```

Apply the checked-in migration and start the API:

```powershell
dotnet ef database update
dotnet run
```

For development with automatic rebuild/restart:

```powershell
dotnet watch run
```

The launch profiles use `http://localhost:5074` and `https://localhost:7125`. OpenAPI and Swagger UI are enabled only in Development; Swagger UI is at `http://localhost:5074/swagger` (or `https://localhost:7125/swagger`).

For future schema changes, run from the API directory:

```powershell
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

To regenerate the initial PostgreSQL migration after clearing the existing migration files, the exact commands are:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The initial migration is already included in this project, so for a normal first run apply it with `dotnet ef database update` rather than scaffolding a duplicate.

## Configuration

The API reads `ConnectionStrings:Default` through standard ASP.NET Core configuration precedence. Development should use user-secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=YOUR_LOCAL_PASSWORD"
```

The committed settings files contain only a `CHANGE_ME` placeholder. For a deployed environment, provide the secret through a managed secret store or the `ConnectionStrings__Default` environment variable rather than committing credentials:

```powershell
$env:ConnectionStrings__Default = "Host=localhost;Port=5432;Database=expensetracker;Username=postgres;Password=YOUR_DEPLOYED_PASSWORD"
```

Application startup fails with a clear configuration error when the `Default` connection string is absent. In Development, pending EF migrations are applied automatically at startup. Other environments apply migrations only when the `RUN_MIGRATIONS` configuration value is exactly `true` (case-insensitive); otherwise, startup leaves the schema unchanged. The test environment always skips migrations.

To opt into migration-on-startup outside Development, set this environment variable:

```powershell
$env:RUN_MIGRATIONS = "true"
```

Migration start and completion are logged. If migration fails, the exception is logged and rethrown so the application fails visibly.

## Railway Deployment

Set `ConnectionStrings__Default` in the Railway service variables to the PostgreSQL connection string, using Railway's PostgreSQL connection details. Set `RUN_MIGRATIONS=true` to apply pending EF Core migrations when the service starts; omit it or set it to `false` to disable startup migrations. The flag is case-insensitive. Development continues to apply migrations automatically, while tests always skip migration startup.

Keep credentials in Railway's environment variables or secret management; do not commit a production connection string.

## Data Model

- **Account** stores a name, type (`Bank`, `Cash`, or `Wallet`), and balance. The balance is persisted and adjusted by transaction operations; it is not a calculated database column.
- **Category** labels transactions, budgets, and savings goals. The database has a unique index on `Name`; the API additionally checks names case-insensitively.
- **Transaction** records a positive amount, type (`Income` or `Expense`), paid flag, date, and account/category references.
- **Budget** stores a positive limit, date, and category. Spent and remaining amounts are computed when status is requested.
- **SavingsGoal** stores a name, target, future deadline, and category. Current and remaining values are computed when goal progress is requested.

```mermaid
erDiagram
    ACCOUNT ||--o{ TRANSACTION : contains
    CATEGORY ||--o{ TRANSACTION : classifies
    CATEGORY ||--o{ BUDGET : limits
    CATEGORY ||--o{ SAVINGS_GOAL : tracks

    ACCOUNT {
        int Id PK
        string Name
        string Type
        decimal Balance "stored, transaction-maintained"
    }
    CATEGORY {
        int Id PK
        string Name UK
    }
    TRANSACTION {
        int Id PK
        decimal Amount
        string Type
        boolean IsPaid
        date Date
        int CategoryId FK
        int AccountId FK
    }
    BUDGET {
        int Id PK
        decimal Limit
        date Time
        int CategoryId FK
        decimal TotalSpent "computed on request"
        decimal RemainingBudget "computed on request"
    }
    SAVINGS_GOAL {
        int Id PK
        string Name
        decimal Target
        date Deadline
        int CategoryId FK
        decimal Current "computed on request"
        decimal Remaining "computed on request"
    }
```

## Business Rules

- A new account starts with a zero balance. Its name must not be blank, and its type must be `Bank`, `Cash`, or `Wallet`.
- Account balance cannot be set with `PATCH`. Creating a transaction applies its effect; updating one reverses the old effect before applying the new one; deleting one reverses its effect.
- Deleting an account referenced by any transaction is blocked with `409 Conflict`.
- Category names cannot be blank and are checked case-insensitively for uniqueness. Deletion is blocked while any transaction, budget, or savings goal references the category.
- Transaction amount must be greater than zero; type must be `Income` or `Expense`; the category and account must exist. Income adds to balance; expense subtracts.
- Budget limit must be greater than zero and its category must exist. Status totals transaction amounts for the same category and calendar month as the budget date. The current implementation sums amounts without filtering by transaction type.
- Savings goal name cannot be blank; target must be greater than zero; deadline must be later than the current UTC date; category must exist. Progress sums transaction amounts for the goal category and does not apply a deadline filter or distinguish transaction types.
- Monetary database columns use `numeric(18,2)`. Date properties are `DateOnly` and map to PostgreSQL `date`.

## API Reference

Success response codes shown below are the endpoint contracts. Validation and missing-resource responses use ProblemDetails formats; endpoint groups are registered in per-entity files rather than MVC controllers.

| Method | Path | Description | Success |
| --- | --- | --- | --- |
| `POST` | `/accounts` | Create account (initial balance is zero) | `201` |
| `GET` | `/accounts` | List accounts | `200` |
| `GET` | `/accounts/{id}` | Get account | `200` |
| `PATCH` | `/accounts/{id}` | Update name/type, not balance | `200` |
| `DELETE` | `/accounts/{id}` | Delete an unreferenced account | `200` |
| `POST` | `/categories` | Create category | `201` |
| `GET` | `/categories` | List categories | `200` |
| `GET` | `/categories/{id}` | Get category | `200` |
| `PATCH` | `/categories/{id}` | Update category name | `200` |
| `DELETE` | `/categories/{id}` | Delete an unreferenced category | `200` |
| `POST` | `/transactions` | Create transaction and update account balance | `201` |
| `GET` | `/transactions` | List transactions with account/category | `200` |
| `GET` | `/transactions/{id}` | Get transaction with account/category | `200` |
| `PATCH` | `/transactions/{id}` | Update transaction and rebalance accounts | `200` |
| `DELETE` | `/transactions/{id}` | Delete transaction and reverse balance effect | `200` |
| `POST` | `/budgets` | Create budget | `201` |
| `GET` | `/budgets` | List budgets | `200` |
| `GET` | `/budgets/{id}` | Get budget | `200` |
| `GET` | `/budgets/{id}/status` | Calculate spending and remaining limit | `200` |
| `PATCH` | `/budgets/{id}` | Update budget | `200` |
| `DELETE` | `/budgets/{id}` | Delete budget | `200` |
| `POST` | `/savings-goals` | Create savings goal | `201` |
| `GET` | `/savings-goals` | List savings goals | `200` |
| `GET` | `/savings-goals/{id}` | Get goal with calculated progress | `200` |
| `PATCH` | `/savings-goals/{id}` | Update savings goal | `200` |
| `DELETE` | `/savings-goals/{id}` | Delete savings goal | `200` |

### Request Examples

The following are request formats for each resource; use IDs returned by the preceding create calls when making related resources:

```powershell
$category = Invoke-RestMethod -Method Post -Uri http://localhost:5074/categories `
  -ContentType "application/json" -Body '{"name":"Groceries"}'
$account = Invoke-RestMethod -Method Post -Uri http://localhost:5074/accounts `
  -ContentType "application/json" -Body '{"name":"Everyday","type":"Bank"}'
$transactionBody = @{
  amount = 42.50; type = "Expense"; isPaid = $true; date = "2026-12-01"
  categoryId = $category.id; accountId = $account.id
} | ConvertTo-Json
$transaction = Invoke-RestMethod -Method Post -Uri http://localhost:5074/transactions `
  -ContentType "application/json" -Body $transactionBody
$budgetBody = @{
  limit = 500; time = "2026-12-01"; categoryId = $category.id
} | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri http://localhost:5074/budgets `
  -ContentType "application/json" -Body $budgetBody
$goalBody = @{
  name = "Travel fund"; target = 2000; deadline = "2027-12-31"; categoryId = $category.id
} | ConvertTo-Json
Invoke-RestMethod -Method Post -Uri http://localhost:5074/savings-goals `
  -ContentType "application/json" -Body $goalBody
```

### Live Response Examples and Test Result

Real response bodies/statuses and the result of the current test run are intentionally not reproduced here: this change could not run the API against PostgreSQL or execute `dotnet test` in the current environment. No output has been fabricated. Capture the `201` create responses, validation `400` ProblemDetails, missing-resource `404`, account/category conflict `409`, budget/savings computed responses, and account balance after transaction create/update/delete once PostgreSQL is available.

## Error Handling

Validation failures return `400` ValidationProblemDetails with field-keyed errors. Missing resources return `404` ProblemDetails; conflicting deletion or category-name cases return `409` ProblemDetails. Unhandled exceptions use the global exception handler: Development includes the underlying exception detail; Production returns a generic detail. OpenAPI documents the error response types for each endpoint.

## Testing

Run the sibling xUnit project from the API directory:

```powershell
dotnet test ..\ExpenseTracker.Tests\ExpenseTracker.Tests.csproj
```

Tests use `WebApplicationFactory<Program>` and replace the database registration with an isolated EF Core InMemory provider. The suite currently defines 20 `[Fact]` cases covering account balance behavior and conflicts, category CRUD, transaction CRUD, budget status, and savings goal progress. The test result has not been measured in this change. EF Core InMemory does not enforce relational database constraints, so these tests do not replace PostgreSQL integration tests.

## Design Decisions and Trade-offs

- This API targets personal use and intentionally has no authentication or multi-user data isolation.
- Per-entity endpoint extension files keep `Program.cs` focused on startup and registration.
- Budget/savings status values are computed on request rather than stored and becoming stale.
- Account balance is stored for efficient reads, but transaction handlers maintain it; direct balance edits are rejected.
- PostgreSQL is used for runtime relational constraints, indexes, and numeric precision. InMemory keeps API tests fast and isolated but does not behave exactly like PostgreSQL.

## Troubleshooting

- **Connection refused:** confirm PostgreSQL is running, listening on port `5432`, and that the configured host/port are correct.
- **Password authentication failed:** set the correct local value with `dotnet user-secrets set "ConnectionStrings:Default" "<connection string>"`; do not put it in a committed settings file.
- **Migration error:** check that the database exists, the connection string points to it, and the PostgreSQL migration has been applied with `dotnet ef database update`.
- **Command says project not found:** run `dotnet ef` commands from `ExpenseTracker.Api`; the tests are in the sibling `ExpenseTracker.Tests` folder.

## Roadmap

- React dashboard for account, budget, and savings summaries.
- Explore bank synchronization through Mono, starting with sandbox or mock data.
- Suggest categories based on transaction descriptions.
- Add authentication and multi-user isolation if the application expands beyond personal use.
- Add PostgreSQL integration tests, for example with Testcontainers.

## Swagger UI Screenshot

_Screenshot placeholder: add a current Swagger UI capture here after running the API in Development._
