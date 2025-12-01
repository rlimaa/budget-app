# Personal Budgeting App – Incremental Implementation Plan

Below is a complete planning package that can be handed off to a code-generation LLM (or followed manually).  
It contains:

1. **A concise but detailed blueprint** of the overall build.
2. **Iterative milestones** (“chunks”) that progressively realise the blueprint.
3. **A second-pass decomposition** of every milestone into safe, testable micro-steps.
4. **A set of ready-to-copy LLM prompts** – one per micro-step – written to drive a test-driven, incremental implementation with no orphaned code.

---

## 1. High-Level Blueprint (Single Pass)

1. **Repository & CI/CD**

   - Git monorepo, GitHub Actions, Pulumi scaffold, Docker files, Aspire.

2. **Backend Skeleton**

   - .NET Core 8 clean-architecture template (Domain, Application, Infrastructure, API).
   - Serilog, MediatR, FluentValidation.
   - PostgreSQL via EF Core, TestContainers for integration tests.

3. **Authentication & Authorization**

   - ASP.NET Identity (PostgreSQL store), JWT bearer, role seeding (Admin, User).

4. **Core Domain**

   - Users, Accounts, Categories, Tags, Transactions (+ value objects & aggregate rules).
   - CQRS commands/queries + validators + handlers.

5. **REST API Layer**

   - Versioned controllers, problem-details middleware, Swagger.

6. **Frontend Scaffold**

   - React 18 + Vite, TypeScript, Bootstrap 5, React Router, TanStack Query, localized i18n.

7. **Feature Vertical Slices**

   - Accounts CRUD (+ unit & integration tests).
   - Categories & Tags CRUD.
   - Transactions with balance projection & currency conversion.
   - Dashboard summary endpoints.

8. **Onboarding Wizard** (frontend + backend helpers).

9. **Settings Page**

10. **Admin Panel** (user management, global settings).

11. **Observability & Hardening** (App Insights, health checks, tracing).

12. **Production Deployment** to Azure Container Apps via Pulumi.

---

## 2. Milestones (First Decomposition)

| ID  | Milestone                  |
| --- | -------------------------- |
| M1  | Repo & Tooling             |
| M2  | Backend Skeleton           |
| M3  | Auth (register/login/JWT)  |
| M4  | Accounts Vertical Slice    |
| M5  | Categories & Tags Slice    |
| M6  | Transactions Slice         |
| M7  | Dashboard Slice            |
| M8  | Frontend Scaffold          |
| M9  | Onboarding Wizard          |
| M10 | Settings Page              |
| M11 | Admin Panel                |
| M12 | Observability & Deployment |

---

## 3. Micro-Steps per Milestone (Second Decomposition)

### Milestone 1 – Repo & Tooling

1. Initialise Git monorepo, commit README & LICENSE.
2. Add `.editorconfig`, `.gitattributes`, GitHub Actions skeleton (`ci.yml`).
3. Add Docker Compose with PostgreSQL & pgAdmin.
4. Add Aspire orchestrator manifest.
5. Add Pulumi project stub (`Pulumi.yaml`, `Pulumi.dev.yaml`).
6. Add solution file `BudgetApp.sln` (empty).

### Milestone 2 – Backend Skeleton

1. Create four projects: Domain, Application, Infrastructure, Api.
2. Reference chain: Domain → Application → Infrastructure → Api.
3. Add MediatR + FluentValidation packages to Application.
4. Configure Serilog for console JSON logging (Program.cs).
5. Initialise EF Core DbContext in Infrastructure (no entities yet).
6. Add xUnit test project (+ FluentAssertions) for Domain.

### Milestone 3 – Auth

1. Domain: add `User` aggregate root (Id, Email, Name, etc.).
2. Infrastructure: integrate ASP.NET Identity with PostgreSQL.
3. Application: `RegisterUserCommand` + handler + unit tests.
4. Api: `/api/auth/register` endpoint + integration test with TestContainers.
5. Application: `LoginUserCommand` returning JWT + tests.
6. Api: `/api/auth/login` + Swagger + integration test.
7. Seed default Admin on startup.

### Milestone 4 – Accounts Slice

1. Domain: `Account` entity (Id, Name, Type, Balances).
2. Application: `CreateAccountCommand` (+ validator, handler, tests).
3. Application: `GetAccountsQuery` (+ handler, tests).
4. Api: AccountsController with POST & GET, integration tests.
5. Frontend stub page calls GET accounts and renders list.

### Milestone 5 – Categories & Tags

1. Domain entities `Category`, `Tag`.
2. CRUD commands/queries & tests.
3. Controllers & integration tests.

### Milestone 6 – Transactions

1. Domain: `Transaction` entity + business rules (positive/negative amount).
2. Currency value object with ISO code + conversion placeholder service.
3. Commands/queries + tests.
4. Update Account balance projection on transaction creation (domain event).
5. Controllers & integration tests.

### Milestone 7 – Dashboard

1. Application: summary DTOs + query (spending, income, balances).
2. Controller endpoint `/api/dashboard/summary`.
3. React dashboard widgets calling the endpoint.

### Milestone 8 – Frontend Scaffold

1. Vite + React template, ESLint + Prettier config.
2. Global style (Bootstrap) and layout (nav/sidebar).
3. Axios client with JWT interceptor.
4. TanStack Query provider.
5. Login/Register pages using new API.
6. ProtectedRoute wrapper checking auth state.

### Milestone 9 – Onboarding Wizard

1. React wizard component with steps (currency, account, categories…).
2. Server endpoints already exist; wire calls.
3. Unit tests for wizard state machine.

### Milestone 10 – Settings Page

1. Get/Update current user endpoint.
2. React form, optimistic update via TanStack Query mutation.

### Milestone 11 – Admin Panel

1. Application & Api: paged list users, update roles.
2. React admin pages, guarded by role.

### Milestone 12 – Observability & Deployment

1. HealthChecks UI + liveness probes.
2. Serilog sinks to App Insights.
3. Pulumi resources: Container App, Postgres Flexible Server.
4. GitHub Actions release workflow.

---

## 4. Ready-To-Use LLM Prompts (Third Decomposition)

### Prompt 1 – Initialise Git Repository

```text
You are working in an empty folder intended for the “Personal Budgeting App”.
Task:
1. Initialise a git repository and create the following files:
   - README.md with a one-paragraph project overview.
   - LICENSE file using the MIT template.
2. Commit the files.

Return the bash commands you would run. Do NOT create any other files.
```

### Prompt 2 – Add Repository Tooling

```text
The repository from Prompt 1 now exists.

Task:
1. Add `.editorconfig` with standard C# & TypeScript rules.
2. Add `.gitattributes` enabling LF line endings and text diff for `.cs`, `.ts`, `.tsx`.
3. Create `.github/workflows/ci.yml` that: • Triggers on push & PR to default branch. • Runs `dotnet build` and `dotnet test` on Ubuntu latest.
4. Provide full file contents and explain where each file should be placed.
5. Include commands to commit the changes.
```

### Prompt 3 – Add Docker Compose & Aspire

```text
Repo contains the files from Prompts 1-2.


Task:
1. Create `docker-compose.yml` with services: • postgres (image **postgres:16-alpine**, env `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`) • pgadmin (image **dpage/pgadmin4**, depends_on: postgres)
2. Create `aspire.json` orchestrator manifest mapping the same containers.
3. Ensure ports 5432 and 5050 are exposed.
4. Provide file contents & commit commands.
5. No application code yet – focus on infra.
```

### Prompt 4 – Create Solution & Projects

```text
Goal: Scaffold backend solution using clean architecture.
Steps:
1. `dotnet new sln -n BudgetApp`
2. `dotnet new classlib -n BudgetApp.Domain`
3. `dotnet new classlib -n BudgetApp.Application`
4. `dotnet new classlib -n BudgetApp.Infrastructure`
5. `dotnet new webapi -n BudgetApp.Api --no-https`
6. Add project references (Domain→Application→Infrastructure→Api).
7. Add all projects to the solution.

Write the bash commands plus the resulting `.csproj` reference XML snippets.

```

### Prompt 5 – Configure Serilog & MediatR

```text
Context: Solution structure from Prompt 4.
Task:
1. Modify `BudgetApp.Api/Program.cs` to: • Use Serilog (console JSON sink). • Add controllers, Swagger, MediatR, FluentValidation.
2. Add Serilog package references to `BudgetApp.Api.csproj`.
3. Add MediatR & FluentValidation references to `BudgetApp.Application.csproj`.
4. Provide code diffs and commit commands.
```

### Prompt 6 – Add Test Projects

```text
Context: Projects exist but no tests.
Task:
1. Create `BudgetApp.Domain.Tests` xUnit project.
2. Reference `BudgetApp.Domain` and NuGet `FluentAssertions`.
3. Add first placeholder test asserting `true` is `true`.
4. Update CI workflow to run tests.
5. Provide file contents and commands.

```

### Prompt 7 – User Aggregate (Domain Layer)

```text
We will implement the User aggregate root.
Requirements: • Properties: Id (Guid), Email (value object), PasswordHash, Name, PrimaryCurrency, Role (enum). • Factory method `Create()` ensuring email format and non-empty password hash. • Method `VerifyPassword(string rawPassword)` returning bool (bcrypt hashing will be plugged later).
Deliverables:
1. `User.cs` in Domain layer.
2. `Email.cs` value object with regex validation.
3. Unit tests in `BudgetApp.Domain.Tests/UserTests.cs` covering: • Successful creation. • Creation failing with invalid email. Return only file contents and test code.
```

### Prompt 8 – Configure EF Core Identity

```text
Context: User aggregate exists.
Task:
1. Add ASP.NET Identity NuGet packages to Api & Infrastructure.
2. In `Infrastructure`, create `ApplicationDbContext` inheriting from `IdentityDbContext<User, IdentityRole<Guid>, Guid>`.
3. Configure `OnModelCreating` to map User aggregate (table `Users`).
4. In `Api/Program.cs`, add identity services, Postgres connection string from env vars.
5. Add initial EF migration `InitialAuth`.
6. Integration test: spin up Postgres TestContainer, run migrations, assert Users table exists.

Return code snippets, migration commands, and integration test class.
```

### Prompt 9 – RegisterUserCommand

```text
Context: Auth infrastructure in place.
Specification:
Command: `RegisterUserCommand` (Email, Password, Name).
Validator: Email format & password min length 8.
Handler: – Reject duplicate email. – Hash password with ASP.NET Identity `IPasswordHasher<User>`. – Persist user via `UserManager`.
Unit tests (handler only) using Fake `UserManager`.
Deliverables: Command, Validator, Handler, Test class.

```

### Prompt 10 – /api/auth/register Endpoint

```text
Context: Register command ready.
Task:
1. Add `AuthController` with `[HttpPost("register")]` mapping to MediatR command.
2. Return 201 Created with Location header `/api/users/{id}`.
3. Integration test using WebApplicationFactory + TestContainer Postgres.

Provide controller code, integration test, updated Swagger screenshot (optional text).
```

### Prompt 11 – Login & JWT

```text
Requirements:
`LoginUserCommand` (Email, Password) validating credentials with `SignInManager`.
On success, issue JWT signed with symmetric key from config, contains sub, name, role, exp 1h. • Endpoint `/api/auth/login` returns `{ token, expires }`.
Unit tests: successful login returns token; wrong password returns validation error (422).
Deliver code & tests.

```

### Prompt 12 – Account Entity & Commands

```text
Domain:
• Account(Id, UserId, Name, Type(enum), InitialBalance, CurrentBalance, CreatedAt).
• Factory ensures InitialBalance >= 0.

Application:
• `CreateAccountCommand` (Name, Type, InitialBalance).
• `GetAccountsQuery` returning list for current user.
Tests:
• Unit tests for factory and command handler. • Integration test hitting POST /api/accounts then GET.
Return files & test classes.
```

### Prompt 13 – Frontend Scaffold

```text
Domain:
• Account(Id, UserId, Name, Type(enum), InitialBalance, CurrentBalance, CreatedAt).
• Factory ensures InitialBalance >= 0.

Application:
• `CreateAccountCommand` (Name, Type, InitialBalance).
• `GetAccountsQuery` returning list for current user.
Tests:
• Unit tests for factory and command handler. • Integration test hitting POST /api/accounts then GET.
Return files & test classes.
```

### Prompt 14 – Accounts React Page

```text
Prerequisite: Backend accounts endpoints available.
Tasks:
1. Create `src/pages/AccountsPage.tsx`:
• `useAccounts()` hook calling `/api/accounts`. • Table listing name, type, balance.
2. `src/pages/AddAccountDialog.tsx` form posts to `/api/accounts`.
3. Wire into sidebar navigation.

Provide component code, React Testing Library tests for list rendering & form submission.

```

### Prompt 15 – Categories & Tags Slice

```text
Prerequisite: Backend accounts endpoints available.
Tasks:
1. Create `src/pages/AccountsPage.tsx`:
• `useAccounts()` hook calling `/api/accounts`. • Table listing name, type, balance.
2. `src/pages/AddAccountDialog.tsx` form posts to `/api/accounts`.
3. Wire into sidebar navigation.

Provide component code, React Testing Library tests for list rendering & form submission.

```

### Prompt 16 – Transactions Slice

```text
Large slice – break into mini-steps inside this prompt:
a) Domain entity & value objects + unit tests.
b) `CreateTransactionCommand` ensures account exists, balance updated via domain event.
c) Integration test verifies balance projection
d) React form & list pages.
e) Chart.js dashboard pulling summary.
Return code & tests for (a) now; future prompts (17-19) will cover b-e.

```

### Prompt 17 – Transaction Command & Balance Update

```text
Continue from 16.
Implement command handler, domain event, event handler updating Account balance.
Tests:
• Unit test: balance correct after 2 incomes & 1 expense.
• Integration test with real DB.
Return code & tests.


```

### Prompt 18 – Transactions API & React Components

```text
Add Controller, routes, integration tests, then React list & add pages.
Deliver:
• Controller code.
• React `TransactionsPage.tsx` & `AddTransactionDialog.tsx`.
• Tests.
```

### Prompt 19 – Dashboard Summary Endpoint & Widget

```text
Application `GetDashboardSummaryQuery`:
• TotalIncome, TotalExpense, NetBalance, TopCategorySpending (last 30 days).
Add endpoint `/api/dashboard/summary` + integration test.
React `DashboardPage`:
• Use TanStack Query to call endpoint.
• Render summary cards.
Provide code & tests.

```

### Prompt 20 – Onboarding Wizard

```text
Frontend only.
Steps:
1. Gather primary currency, monthly budget day.
2. Create first account.
3. Create initial categories.
4. Add first income transaction. Use existing endpoints.

Provide:
• Wizard component with stepper.
• State machine tests.
```

### Prompt 21 – Settings Page & Admin Panel

```text
Split into two parts:
A. Settings Page
   – API endpoint `/api/users/me` GET/PUT.
   – React form with optimistic update & toast.
B. Admin Panel
   – API `/api/admin/users` with pagination.
   – React table, enable/disable users.
Provide code & tests for part A first; schedule part B to next prompt if size too big.

```

### Prompt 22 – Observability & Pulumi

```text
Infra:
1. Add Serilog App Insights sink.
2. Add `/healthz` and `/readyz` endpoints with ASP.NET HealthChecks; expose via Swagger.
3. Pulumi:
   • Azure Container App for API.
   • Azure Database for PostgreSQL.
   • Managed identity & key vault for secrets.

Provide Pulumi C# program and GitHub Actions release job snippet.

```

## 5. Review Notes

- Every prompt introduces a single, coherent slice of work that can be coded and tested independently.
- Prompts intentionally reference prior files so the model reuses existing structure – avoiding orphan code.
- Unit tests are introduced before or together with implementation.
- Integration tests rely on TestContainers for deterministic DB state.
- Frontend and backend evolve in parallel once the minimal auth scaffold is done.
- Complexity never jumps by more than one concept per prompt (e.g., balance projection added only after transactions entity exists).

You can iterate further by splitting any large prompt (e.g., Prompt 16) into more granular sub-prompts, but for most teams these steps strike a good balance between progress and safety.
