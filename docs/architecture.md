# SMIT HR & Payroll Architecture

## Solution View
SMIT is designed as a modular HR and payroll platform for Saudi Arabia with clear boundaries between domain rules, application workflows, infrastructure adapters, and delivery concerns.

```mermaid
flowchart LR
    UI[React Web App\\nVite + Tailwind + i18n] --> API[ASP.NET Core API]
    API --> APP[Application Layer\\nCQRS + MediatR + Validation]
    APP --> DOM[Domain Layer\\nEntities + Value Objects + Rules]
    API --> INF[Infrastructure Layer\\nEF Core + SQL Server + Integrations]
    INF --> SQL[(SQL Server)]
    INF --> GOSI[GOSI Adapter]
    INF --> MUDAD[Mudad / WPS Adapter]
    INF --> QIWA[Qiwa Adapter]
    APP -. interfaces .-> INF
    DOM -. pure business rules .-> APP
```

## Core Modules
- `HR Core`: employees, organization, lifecycle, documents, manager relationships.
- `Payroll`: salary structures, payroll runs, GOSI, EOSB, payslips, off-cycle adjustments.
- `Attendance`: shifts, punches, overtime, leave balances, approval flows.
- `Compliance`: Mudad SIF generation, GOSI reporting, Qiwa contract sync, payroll reconciliation.
- `Talent`: recruitment, onboarding, performance cycles, KPI/OKR tracking.
- `Expense`: claims, travel, approvals, reimbursements.

## Backend Project Layout
```text
backend/
  Domain/
  Application/
  Infrastructure/
  API/
```

## Employee Module Scope In This Iteration
- Employee aggregate with Saudi-ready identity and bank account information.
- CQRS commands and queries for create, update, status change, get-by-id, and paged listing.
- FluentValidation pipeline behavior.
- EF Core SQL Server persistence with owned value objects.
- REST API endpoints with filtering, pagination, and exception-to-ProblemDetails mapping.
- JWT and role-based authorization scaffolding for `Admin`, `HR`, and `Employee`.

## Planned Expansion Path
1. Add authentication and identity persistence.
2. Add organizational hierarchy and approval chains.
3. Add payroll engine and calculation services.
4. Add attendance/time events and leave accrual rules.
5. Add Saudi compliance adapters and file-generation workflows.
6. Add React frontend with bilingual UX and dashboards.
