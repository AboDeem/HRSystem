# AGENTS.md

## Purpose
This repository hosts the SMIT HR & Payroll platform. Every change must preserve Clean Architecture boundaries, Saudi HR/payroll compliance readiness, and enterprise-grade maintainability.

## Architecture Rules
- `backend/Domain` contains entities, enums, value objects, and domain rules only. No infrastructure, web, or framework dependencies.
- `backend/Application` contains use cases, DTOs, validators, interfaces, authorization constants, and orchestration logic. It may depend on `Domain` only.
- `backend/Infrastructure` contains EF Core, repository implementations, integrations, and persistence concerns. It may depend on `Application` and `Domain`.
- `backend/API` contains controllers, authentication, authorization, exception handling, and API contracts. It may depend on `Application` and `Infrastructure`.
- Dependencies must always point inward. Never reference `Infrastructure` from `Application` or `Domain`.

## Naming Conventions
- Projects use the `SMIT.HR.*` naming pattern.
- Types use `PascalCase`.
- Private fields use `_camelCase`.
- Method parameters and locals use `camelCase`.
- Async methods end with `Async`.
- Commands use the suffix `Command`, queries use `Query`, validators use `Validator`, DTOs use `Dto`.
- Database tables use singular aggregate names only when required by legacy integration; otherwise prefer plural table names.

## Folder Rules
- Group backend code by business capability inside each layer, for example `Employees`, `Payroll`, `Attendance`, `Compliance`.
- Keep one public type per file unless the file contains small related records for the same feature.
- API request/response contracts live under `backend/API/Contracts`.
- EF Core entity configurations live under `backend/Infrastructure/Persistence/Configurations`.
- Shared cross-cutting application primitives live under `backend/Application/Common`.
- Architecture or decision docs go under `docs/`.

## Documentation Log
- Keep `docs/system-overview-and-change-log.txt` and `docs/system-overview-and-change-log.en.txt` updated whenever code changes.
- Each code change entry must include the local date and time, a clear summary, affected files or layers, and the verification performed.
- Documentation-only changes may still be recorded when they alter system guidance or architecture notes.

## API Design Rules
- Use RESTful routes under `/api`.
- Controllers must stay thin and delegate business logic to MediatR handlers.
- Always support pagination for list endpoints.
- Use filtering through query string parameters, never ad-hoc POST search endpoints for simple lists.
- Return `ProblemDetails` for exceptions and validation failures.
- Use `CreatedAtAction` for successful resource creation.
- Keep DTOs stable and avoid leaking EF entities outside Infrastructure.

## Coding Standards
- Target `.NET 8` or newer unless the team deliberately upgrades the full solution.
- Nullable reference types must stay enabled.
- Prefer explicit domain methods over public property setters for invariant changes.
- Add concise comments only where the intent is non-obvious.
- When adding explanatory code comments, keep them concise and write paired English and Arabic comments in the same code block.
- Validate incoming commands and queries with FluentValidation.
- Use manual mapping unless a mapping library materially reduces repetition without hiding intent.
- Preserve Saudi compliance data points such as national identifier, GOSI eligibility, and WPS-ready bank details.

## Frontend Standards
- Use React with Vite and Tailwind.
- Keep pages under `frontend/src/pages`, reusable UI under `frontend/src/components`, API clients under `frontend/src/services`, and shared state under `frontend/src/store`.
- Build responsive layouts first and keep localization-ready text out of component logic where possible.

## Git Standards
- Use Conventional Commits, for example `feat(employee): add employee creation workflow`.
- Keep commits focused on one logical change.
- Do not mix formatting-only changes with functional work unless the formatting is required for the feature.
- Never commit secrets, production credentials, or local environment files.

## Review Checklist
- Does the change respect layer boundaries?
- Are naming and folder conventions followed?
- Are validation, pagination, and error handling covered?
- Does the change preserve Saudi payroll/compliance extensibility?
- Are tests or verification steps documented when automation is not yet present?
