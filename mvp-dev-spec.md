# Personal Budgeting App – Comprehensive Developer Specification (MVP)

## 1. Overview

A web application to manage personal budgets for multiple users, tracking income and expenses, visualizing trends and comparisons, with modular, clean architecture using **.NET Core** backend and **React** frontend.

**MVP Scope:** Core functionality for multiple users, hybrid budgeting, accounts, transactions, dashboard, onboarding, admin panel, settings, monitoring, and local dev environment.

---

## 2. Users & Roles

- **Standard User**

  - Manage own budget, accounts, transactions
  - View dashboard, reports, categories, and tags

- **Admin**

  - Manage all users
  - Manage global settings, shared tags
  - Access admin dashboard

- **Authentication & Security**

  - Email + password
  - Secure password hashing via ASP.NET Identity / bcrypt
  - HTTPS enforced
  - Role-based access control
  - Audit logging for key actions (Phase 2)

---

## 3. Core Features

### 3.1 Transactions

- Income & expense entries
- Multi-currency support; conversion to primary currency
- Optional recurring transactions (Phase 2)
- Linked to accounts/wallets

### 3.2 Accounts / Wallets

- Hybrid model: balance auto-updated from transactions + optional manual adjustment
- Multi-account support per user

### 3.3 Categories & Tags

- Flat categories per user
- Shared tags across users

### 3.4 Budgeting

- Hybrid budgeting: planned vs actual
- Flexible period (monthly or custom)

### 3.5 Dashboard & Charts

- Spending vs budget per category
- Income vs expense balance trend
- Cash flow trend
- Category breakdown (pie/donut)
- Net worth trend (account balances)
- Recurring expense summary (Phase 2)
- EUR/BRL exchange trend (Phase 2)

### 3.6 Onboarding Wizard

Steps for first-time users:

1. Welcome & intro
2. Set primary currency
3. Set monthly budget start date
4. Create first account/wallet
5. Create initial categories
6. Add first income/expense
7. Enable notification preferences
8. Review dashboard

### 3.7 Admin Panel

- Manage users (create/edit/delete)
- View all user data
- Manage global settings & categories
- System analytics (monitoring)

### 3.8 Settings Page

- Name, email
- Primary currency
- Timezone
- Locale / number & date format
- Monthly budget start date
- Notification preferences (Phase 2)

### 3.9 Error Handling & Feedback

- Toast/snackbar notifications
- Inline form validation
- Dedicated error pages (404/500)
- Global React error boundary
- Automatic client-side error reporting to backend/App Insights
- Retry UI for failed operations

---

## 4. Technology Stack

### 4.1 Backend

- **.NET Core 8**
- **Clean Architecture**: Domain, Application, Infrastructure, API layers
- **CQRS + MediatR**
- REST API
- PostgreSQL database
- Serilog for local logging, Application Insights in production

### 4.2 Frontend

- **React**
- **Bootstrap 5** for UI components
- Responsive dashboard, charts, tables, forms

### 4.3 DevOps / Deployment

- **Monorepo**: backend + frontend + IaC + shared libraries
- **Docker**: local dev and containerized builds
- **Aspire**: local orchestration
- **Azure**: production deployment

  - API in **Azure Container Apps**

- **Pulumi** for Infrastructure as Code
- **GitHub Actions** for CI/CD

  - Build frontend & backend
  - Run unit & integration tests
  - Build Docker images
  - Deploy to Azure Container Apps via Pulumi

### 4.4 Testing Plan

- Unit + integration tests included for backend and frontend
- UI/end-to-end tests planned for Phase 2
- Continuous testing via CI pipeline
- Local test environment with Docker and Aspire

---

## 5. Database Schema Outline (PostgreSQL)

**Tables:**

1. **Users**

   - id (PK), name, email, password_hash, role, primary_currency, timezone, locale, budget_cycle_start
   - created_at, updated_at

2. **Accounts**

   - id (PK), user_id (FK), name, type, initial_balance, current_balance
   - created_at, updated_at

3. **Categories**

   - id (PK), user_id (FK), name
   - created_at, updated_at

4. **Tags**

   - id (PK), name (shared), created_at

5. **Transactions**

   - id (PK), account_id (FK), category_id (FK), amount, currency, converted_amount, type, date, description
   - recurring_id (FK, nullable, Phase 2)
   - created_at, updated_at

6. **RecurringTransactions** (Phase 2)

   - id (PK), user_id (FK), type, frequency, amount, currency, next_occurrence, mode (auto/manual)
   - created_at, updated_at

7. **AuditLogs** (Phase 2)

   - id (PK), user_id (FK), action, details, timestamp

---

## 6. API Endpoints (REST)

**Authentication**

- POST `/api/auth/register`
- POST `/api/auth/login`
- POST `/api/auth/logout`

**Users**

- GET `/api/users` (admin)
- GET `/api/users/{id}`
- PUT `/api/users/{id}`
- DELETE `/api/users/{id}` (admin)

**Accounts**

- GET `/api/accounts`
- POST `/api/accounts`
- PUT `/api/accounts/{id}`
- DELETE `/api/accounts/{id}`

**Transactions**

- GET `/api/transactions`
- POST `/api/transactions`
- PUT `/api/transactions/{id}`
- DELETE `/api/transactions/{id}`

**Categories**

- GET `/api/categories`
- POST `/api/categories`
- PUT `/api/categories/{id}`
- DELETE `/api/categories/{id}`

**Tags**

- GET `/api/tags`
- POST `/api/tags`
- PUT `/api/tags/{id}`
- DELETE `/api/tags/{id}`

**Dashboard / Reports**

- GET `/api/dashboard/summary`
- GET `/api/dashboard/charts`
- GET `/api/dashboard/networth`

**Admin**

- GET `/api/admin/users`
- GET `/api/admin/settings`
- PUT `/api/admin/settings`

---

## 7. Frontend Components / UI Flow

**Pages / Components:**

1. Login / Register
2. Onboarding Wizard
3. Dashboard

   - Summary cards
   - Charts (spending, cash flow, net worth)

4. Accounts (list, create, edit)
5. Transactions (list, add, edit, delete)
6. Categories / Tags
7. Settings
8. Admin Panel (users, global settings)
9. Error pages (404/500)
10. Toast / inline validation components

**Navigation:**

- Top nav / sidebar: Dashboard | Accounts | Transactions | Categories | Tags | Settings | Admin (if admin)

---

## 8. Dev Environment

- Docker compose for API + frontend + PostgreSQL
- Aspire to orchestrate local environment
- Hot reload for React
- Local logging with Serilog
- Local SMTP server for testing emails (Phase 2)

---

## 9. Security

- HTTPS enforced
- Secure password hashing
- Role-based access control (admin vs standard)
- Audit logging (Phase 2)
- Input validation on backend & frontend

---

## 10. Phase 2 / Future Enhancements

- Recurring transactions
- CSV import / CSV + PDF export
- Email notifications (budget alerts & monthly summary)
- EUR/BRL exchange trend chart
- Audit logs
- UI testing & E2E tests
- Forecasting / projections
- Multi-tenant / SaaS readiness
- Advanced analytics
