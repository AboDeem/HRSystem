# Backend Steps

## Current Backend Progress
1. `Foundation`: solution, layer boundaries, package management, exception handling, and EF Core base setup.
2. `HR Core - Employees`: employee aggregate, CQRS handlers, validation, repository, API endpoints, and initial migration.
3. `Auth`: application users, password hashing, JWT generation, default admin seeding, `/api/auth` endpoints, and auth migration.

## Implemented Endpoints
- `POST /api/auth/login`
- `POST /api/auth/register`
- `GET /api/auth/me`
- `GET /api/employees`
- `GET /api/employees/{id}`
- `POST /api/employees`
- `PUT /api/employees/{id}`
- `PUT /api/employees/{id}/status`

## Recommended Next Backend Step
4. `Organization + Employee Lifecycle`
- Departments and positions
- Manager hierarchy
- Contract and onboarding status
- Employee documents metadata

## After That
5. `Payroll Core`
- Salary components
- Payroll periods and runs
- GOSI calculation services
- Payslip model

6. `Attendance`
- Work schedules
- Time entries
- Overtime rules
- Leave requests and balances

7. `Compliance`
- Mudad SIF generation
- Qiwa contract sync abstraction
- GOSI reporting model
