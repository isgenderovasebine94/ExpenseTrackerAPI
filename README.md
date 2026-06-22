# Expense Tracker API

A professional ASP.NET Core Web API project for tracking and managing personal expenses.

## Features

* JWT Authentication & Authorization
* User Registration & Login
* Expense Management (CRUD Operations)
* Entity Framework Core
* SQL Server Database
* Repository Pattern
* Service Layer Architecture
* DTO Pattern
* Dependency Injection
* Swagger / OpenAPI Documentation
* Global Exception Handling Middleware
* Clean Architecture Principles

## Technologies Used

* ASP.NET Core 10
* C#
* Entity Framework Core
* SQL Server
* JWT Bearer Authentication
* Swagger / OpenAPI
* LINQ

## Project Structure

```text
ExpenseTrackerAPI
│
├── Controllers
│   ├── AuthController
│   └── ExpensesController
│
├── Models
│   ├── User
│   └── Expense
│
├── DTOs
│   ├── RegisterDto
│   ├── LoginDto
│   ├── CreateExpenseDto
│   └── UpdateExpenseDto
│
├── Repositories
│   ├── IExpenseRepository
│   └── ExpenseRepository
│
├── Services
│   ├── IExpenseService
│   ├── ExpenseService
│   └── JwtService
│
├── Middlewares
│   └── ExceptionMiddleware
│
├── Data
│   └── ApplicationDbContext
│
└── Program.cs
```

## Authentication

The API uses JWT (JSON Web Token) authentication.

### Register

```http
POST /api/Auth/register
```

### Login

```http
POST /api/Auth/login
```

Returns a JWT token that can be used to access protected endpoints.

## Expense Endpoints

### Get All Expenses

```http
GET /api/Expenses
```

### Get Expense By Id

```http
GET /api/Expenses/{id}
```

### Create Expense

```http
POST /api/Expenses
```

### Update Expense

```http
PUT /api/Expenses/{id}
```

### Delete Expense

```http
DELETE /api/Expenses/{id}
```

## Architecture

This project follows modern ASP.NET Core development practices:

* Repository Pattern for data access abstraction
* Service Layer for business logic
* DTO Pattern for request and response models
* Dependency Injection for loose coupling
* JWT Authentication for API security
* Middleware for centralized exception handling

## Author

**Sebine Isgenderova**

Junior .NET Backend Developer

GitHub: https://github.com/isgenderovasebine94

```
```
