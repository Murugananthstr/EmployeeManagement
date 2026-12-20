# EmployeeManagement

A small REST API for managing employees, built with ASP.NET Core Web API, Entity Framework Core, and SQLite.

## Prerequisites

- .NET 8 SDK (or later LTS)

## Getting started

```bash
cd EmployeeManagement.Api
dotnet run
```

On first run the SQLite database (`employees.db`) is created and seeded with 3 sample employees.

- API base URL: `http://localhost:5080/api/employees`
- Swagger UI: `http://localhost:5080/swagger`

## Endpoints

| Method | Route | Description |
| ------ | ----- | ----------- |
| `GET` | `/api/employees?department=&search=` | List employees, with optional department and search filters |
| `GET` | `/api/employees/{id}` | Get an employee by id |
| `POST` | `/api/employees` | Create an employee (`201 Created`) |
| `PUT` | `/api/employees/{id}` | Update an employee |
| `DELETE` | `/api/employees/{id}` | Soft-delete an employee (sets `IsActive = false`) |

## Project structure

```
EmployeeManagement.sln
EmployeeManagement.Api/
  Controllers/EmployeesController.cs
  Data/AppDbContext.cs
  Dtos/EmployeeDtos.cs
  Models/Employee.cs
  Program.cs
```
