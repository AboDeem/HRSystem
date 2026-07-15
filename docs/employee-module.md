# Employee Module

This repository already includes an `Employees` capability implemented with Clean Architecture across the backend layers. The files below form the core Employee module.

## Domain

- `backend/Domain/Employees/Employee.cs`
  Defines the `Employee` aggregate root and protects invariants through factory and behavior methods such as `Create`, `UpdateProfile`, and `ChangeStatus`.

- `backend/Domain/Employees/ValueObjects/LocalizedName.cs`
  Encapsulates bilingual employee names so English and Arabic values are validated together.

- `backend/Domain/Employees/ValueObjects/NationalIdentifier.cs`
  Models the employee identity document in a Saudi-compliance-friendly way using document type plus number.

- `backend/Domain/Employees/ValueObjects/EmployeeBankAccount.cs`
  Stores WPS-ready bank details as a value object instead of scattering bank fields across the entity.

- `backend/Domain/Employees/Enums/Gender.cs`
  Declares supported gender values used by the employee aggregate and API contracts.

- `backend/Domain/Employees/Enums/EmploymentStatus.cs`
  Defines the employee lifecycle states such as draft, active, or terminated.

- `backend/Domain/Employees/Enums/DocumentType.cs`
  Represents supported identity-document categories for national ID, iqama, passport, and similar cases.

## Application

- `backend/Application/Employees/Dtos/EmployeeDto.cs`
  Exposes the full employee shape returned by create, update, and get-by-id use cases.

- `backend/Application/Employees/Dtos/EmployeeListItemDto.cs`
  Provides a lean DTO for paginated employee lists.

- `backend/Application/Abstractions/Persistence/IEmployeeRepository.cs`
  Defines the persistence contract consumed by application handlers without referencing EF Core or infrastructure details.

- `backend/Application/Employees/Common/EmployeeFilter.cs`
  Carries pagination and filtering input from queries into the repository layer.

- `backend/Application/Employees/Common/EmployeeMappings.cs`
  Performs explicit mapping from domain entities to DTOs to keep intent visible.

- `backend/Application/Employees/Commands/CreateEmployee/CreateEmployeeCommand.cs`
  Contains the create command, FluentValidation rules, and the handler that creates an employee aggregate and saves it through the repository.

- `backend/Application/Employees/Commands/UpdateEmployee/UpdateEmployeeCommand.cs`
  Updates an existing employee while preserving domain rules and uniqueness checks.

- `backend/Application/Employees/Commands/ChangeEmployeeStatus/ChangeEmployeeStatusCommand.cs`
  Changes employment status and handles termination-date rules through the domain aggregate.

- `backend/Application/Employees/Queries/GetEmployeeById/GetEmployeeByIdQuery.cs`
  Retrieves a single employee by identifier and returns a stable DTO.

- `backend/Application/Employees/Queries/GetEmployees/GetEmployeesQuery.cs`
  Supports paginated employee listing with optional search and filters.

## Infrastructure

- `backend/Infrastructure/Persistence/HrDbContext.cs`
  Registers the `Employees` DbSet and applies audit timestamps during save operations.

- `backend/Infrastructure/Persistence/Configurations/EmployeeConfiguration.cs`
  Maps the employee aggregate and owned value objects to the database schema using EF Core configuration.

- `backend/Infrastructure/Persistence/Repositories/EmployeeRepository.cs`
  Implements `IEmployeeRepository` using EF Core for existence checks, single-item retrieval, and paginated lists.

- `backend/Infrastructure/DependencyInjection.cs`
  Wires the employee repository and unit of work into dependency injection.

## API

- `backend/API/Contracts/Employees/CreateEmployeeRequest.cs`
  Defines the request body for employee creation.

- `backend/API/Contracts/Employees/UpdateEmployeeRequest.cs`
  Defines the request body for employee profile updates.

- `backend/API/Contracts/Employees/ChangeEmployeeStatusRequest.cs`
  Defines the request body for status updates such as termination.

- `backend/API/Contracts/Employees/GetEmployeesRequest.cs`
  Defines query-string parameters for pagination and filtering.

- `backend/API/Controllers/EmployeesController.cs`
  Exposes REST endpoints under `/api/employees` and delegates all business work to MediatR handlers to keep the controller thin.

- `backend/API/Program.cs`
  Registers application and infrastructure services, authentication, exception handling, and controller routing for the Employee API.

## Endpoints

- `GET /api/employees`
  Returns a paginated employee list.

- `GET /api/employees/{id}`
  Returns employee details by ID.

- `POST /api/employees`
  Creates a new employee and returns `201 Created`.

- `PUT /api/employees/{id}`
  Updates employee profile details.

- `PUT /api/employees/{id}/status`
  Changes the employee status.
