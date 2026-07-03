# Product Management API

A RESTful Product Management API built using **ASP.NET Core 8**, following **Clean Architecture** principles.

---

## Features

- ASP.NET Core 8 Web API
- Clean Architecture
- Entity Framework Core
- SQL Server
- CRUD Operations
- AutoMapper
- FluentValidation
- Global Exception Middleware
- JWT Authentication
- Refresh Token Strategy
- Role-Based Authorization
- API Versioning
- Serilog Logging
- Swagger UI
- Unit Testing (xUnit + Moq)
- Integration Testing
- Docker Support

---

## Project Structure

```
ProductManagementSolution
│
├── src
│   ├── API
│   ├── Application
│   ├── Domain
│   └── Infrastructure
│
├── tests
│   ├── API.Tests
│   ├── Application.Tests
│   └── Infrastructure.Tests
│
├── Dockerfile
├── docker-compose.yml
└── README.md
```

---

## Technologies

- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- AutoMapper
- FluentValidation
- Serilog
- JWT Authentication
- Swagger
- xUnit
- Moq
- Docker

---

## API Endpoints

### Authentication

| Method | Endpoint |
|---------|----------|
| POST | /api/v1/Auth/login |
| POST | /api/v1/Auth/refresh |

### Products

| Method | Endpoint |
|---------|----------|
| GET | /api/v1/Products |
| GET | /api/v1/Products/{id} |
| POST | /api/v1/Products |
| PUT | /api/v1/Products/{id} |
| DELETE | /api/v1/Products/{id} |

---

## Authentication

Login using:

```
Username : admin
Password : admin123
```

Copy the Access Token and use it in Swagger.

```
Bearer YOUR_TOKEN
```

---

## Database

Update the connection string in

```
API/appsettings.json
```

Run Migration

```
Add-Migration InitialCreate
Update-Database
```

---

## Running the Application

```
dotnet restore
dotnet build
dotnet run
```

Swagger

```
https://localhost:7099/swagger
```

---

## Running Tests

```
dotnet test
```

---

## Docker

Build

```
docker build -t productapi -f src/API/Dockerfile .
```

Run

```
docker compose up --build
```

---

## Author

Rutuja Gandule