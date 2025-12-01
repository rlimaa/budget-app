# todo.md – Personal Budgeting App ✅

Use this file as a living, tick-box roadmap.  
Check **every** box (☐ → ☑) before you move to the next milestone.

---

## Legend

- ☐ = not started
- ◔ = in progress / partially complete
- ☑ = finished & merged to `main`

---

## M1 – Repository & Tooling 🗂️

- ☐ Initialise a new **git** repo (`git init`, first commit).
- ☐ Create and commit:
  - ☐ README.md (project overview).
  - ☐ LICENSE (MIT template).
- ☐ Add `.editorconfig` with C# + TS rules.
- ☐ Add `.gitattributes` (LF endings, diff linguist).
- ☐ Add **GitHub Actions** workflow `.github/workflows/ci.yml`
  - ☐ Trigger: push & PR to default branch.
  - ☐ Jobs: `dotnet build`, `dotnet test`.
- ☐ Add `docker-compose.yml`
  - ☐ `postgres` service (16-alpine, env vars).
  - ☐ `pgadmin` service (depends_on postgres).
  - ☐ Expose 5432 & 5050.
- ☐ Add `aspire.json` orchestrator manifest matching compose services.
- ☐ Scaffold **Pulumi** project (`Pulumi.yaml`, `Pulumi.dev.yaml`).
- ☐ Create empty solution file `BudgetApp.sln`.
- ☐ Push branch & open PR; merge when CI passes.

---

## M2 – Backend Skeleton 🏗️

- ☐ Create projects
  - ☐ `BudgetApp.Domain` (class lib).
  - ☐ `BudgetApp.Application` (class lib).
  - ☐ `BudgetApp.Infrastructure` (class lib).
  - ☐ `BudgetApp.Api` (ASP.NET Core Web API).
- ☐ Add project references: Domain → Application → Infrastructure → Api.
- ☐ Add projects to `BudgetApp.sln`.
- ☐ Install NuGet packages
  - Application: MediatR, FluentValidation.
  - Api: Serilog.AspNetCore, Serilog.Sinks.Console.
- ☐ Configure **Serilog** in `Program.cs` (JSON console).
- ☐ Add placeholder `ApplicationDbContext` (no entities yet).
- ☐ Add test project `BudgetApp.Domain.Tests`
  - ☐ Reference Domain.
  - ☐ Install xUnit + FluentAssertions.
  - ☐ Add “true is true” placeholder test.
- ☐ Update CI to restore, build & test all projects.
- ☐ Commit & merge.

---

## M3 – Authentication 🔐

### Domain

- ☐ `User` aggregate root

  - ☐ Properties: Id, Email (VO), PasswordHash, Name, PrimaryCurrency, Role.
  - ☐ Factory `Create()` with validation.
  - ☐ `VerifyPassword()` stub.

- ☐ `Email` value object (regex validation).

- ☐ Unit tests for User (success + invalid email failure).

### Infrastructure

- ☐ Add ASP.NET Identity packages.
- ☐ `ApplicationDbContext` → inherit `IdentityDbContext<User, IdentityRole<Guid>, Guid>`.
- ☐ Map User to table `Users` in `OnModelCreating`.
- ☐ Add Postgres connection string binding (env vars).

### Api

- ☐ Register Identity services + EF Core Postgres provider.
- ☐ Configure password hasher & Identity options.
- ☐ Add initial EF migration `InitialAuth`.
- ☐ Integration test: Postgres TestContainer, run migrations, assert Users table exists.

### Application

- ☐ `RegisterUserCommand`
  - ☐ Record definition (Email, Password, Name).
  - ☐ Validator (email format, pwd ≥ 8 chars).
  - ☐ Handler (duplicate-email guard, hash pwd, persist via UserManager).
- ☐ Unit tests for handler (success, duplicate, invalid).

- ☐ `LoginUserCommand`
  - ☐ Validator (non-empty fields).
  - ☐ Handler with SignInManager verify.
  - ☐ Issue JWT (sub, name, role, exp 1 h).

### Api Endpoints

- ☐ `POST /api/auth/register` → 201 Created.
- ☐ `POST /api/auth/login` → { token, expires }.

### Tests

- ☐ Integration tests for both endpoints (WebApplicationFactory + TestContainer).

- ☐ Merge to `main`.

---

## M4 – Accounts Vertical Slice 💳

### Domain

- ☐ `Account` entity (Id, UserId, Name, Type enum, InitialBalance, CurrentBalance, CreatedAt).
- ☐ Factory validating InitialBalance ≥ 0.
- ☐ Unit tests for factory.

### Application

- ☐ `CreateAccountCommand` (+ validator, handler).
- ☐ `GetAccountsQuery` (list accounts for current user).
- ☐ Unit tests for command & query handlers.

### Api

- ☐ `AccountsController`
  - ☐ POST `/api/accounts`.
  - ☐ GET `/api/accounts`.
- ☐ Integration tests (POST then GET).

### Frontend (stub)

- ☐ Minimal page fetching `/api/accounts` and rendering JSON.

- ☐ Merge branch.

---

## M5 – Categories & Tags 🏷️

### Domain

- ☐ `Category` entity.
- ☐ `Tag` entity.

### Application

- ☐ CRUD commands & queries for both.
- ☐ Validators.
- ☐ Unit tests.

### Api

- ☐ `CategoriesController` & `TagsController` (CRUD).
- ☐ Integration tests.

### Frontend

- ☐ React page listing & creating categories/tags.
- ☐ Tests with React Testing Library.

---

## M6 – Transactions 💸

### Domain

- ☐ `Transaction` entity: Id, AccountId, CategoryId, Amount, Currency, Date, Note.
- ☐ Currency value object (ISO 4217).
- ☐ Business rules (expense < 0, income > 0).
- ☐ Domain event `TransactionCreated`.
- ☐ Unit tests.

### Application

- ☐ `CreateTransactionCommand`
  - ☐ Validate account exists.
  - ☐ Publish `TransactionCreated`.
- ☐ Event handler updates Account.CurrentBalance.
- ☐ `GetTransactionsQuery` (filter by date/user).
- ☐ Unit tests (balance projection after multiple tx).

### Api

- ☐ `TransactionsController` (POST, GET).
- ☐ Integration tests (balance projection).

### Frontend

- ☐ Transactions list & add dialog.
- ☐ Unit/integration tests.

---

## M7 – Dashboard 📊

- ☐ Application query `GetDashboardSummaryQuery`
  - ☐ TotalIncome / TotalExpense / NetBalance.
  - ☐ TopCategorySpending (30 days).
- ☐ Api endpoint `/api/dashboard/summary`.
- ☐ Integration test.
- ☐ React dashboard page (summary cards, charts).
- ☐ Tests.

---

## M8 – Frontend Scaffold 🖥️

- ☐ Initialise Vite + React TS project.
- ☐ ESLint & Prettier config.
- ☐ Add Bootstrap & global layout (sidebar, navbar).
- ☐ Configure Axios instance with JWT interceptor.
- ☐ Add TanStack Query provider.
- ☐ Implement AuthContext (login, logout, persist token).
- ☐ Pages: Login, Register.
- ☐ ProtectedRoute component.
- ☐ Jest tests for AuthContext.

---

## M9 – Onboarding Wizard ✨

- ☐ React wizard component (currency → first account → categories → first income).
- ☐ Call existing endpoints.
- ☐ Unit tests for wizard state machine.

---

## M10 – Settings Page ⚙️

- ☐ Api: `/api/users/me` GET & PUT endpoints.
- ☐ React Settings page (profile, currency, etc.).
- ☐ Optimistic update with toast notifications.
- ☐ Tests.

---

## M11 – Admin Panel 🛂

- ☐ Api: `/api/admin/users` (paged, role update).
- ☐ React Admin section (user table, enable/disable, role changes).
- ☐ Access guarded by role.
- ☐ Tests.

---

## M12 – Observability & Deployment 🚀

- ☐ Add `/healthz` & `/readyz` endpoints; wire ASP.NET HealthChecks UI.
- ☐ Serilog sink to Azure App Insights.
- ☐ Pulumi TS program:
  - ☐ Azure Container App for Api (managed identity).
  - ☐ Azure Database for Postgres.
  - ☐ Azure Key Vault (secrets, connection strings).
- ☐ GitHub Actions release workflow (build → push container → Pulumi up).
- ☐ Merge when smoke tests pass in staging.

---

## Continuous Quality Gates 🧪

- ☐ **Unit test** coverage ≥ 80 %.
- ☐ **Integration tests** green in CI (TestContainers).
- ☐ ESLint/Prettier pass on every commit.
- ☐ Dependabot alerts resolved weekly.

---

Happy building — tick those boxes! 🎉
