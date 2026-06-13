# Event Management API Prompt

This repository is a .NET 8 Web API for event management with user authentication and authorization.

## Project Overview

- **Framework:** .NET 8 Web API
- **Auth:** JWT Authentication
- **Authorization:** Role-based access control (Admin/User)
- **Database:** Entity Framework Core with SQL Server
- **API Documentation:** Swagger/OpenAPI

## Key Responsibilities

- Support user registration and login
- Generate JWT tokens for authenticated users
- Manage user roles and restrict endpoints based on role
- Persist users, roles, events, and bookings in SQL Server

## Main Areas

- `Controllers/`
  - `AuthController.cs` for registration and login
  - `BookingController.cs`, `EventsController.cs`, `ValuesController.cs` for protected API endpoints
- `Services/`
  - Business logic and authentication services
- `Repositories/`
  - Data access abstractions and implementations
- `Models/`
  - Entity and request/response models
- `Data/`
  - `ApplicationDbContext.cs` for EF Core context
- `Program.cs`
  - Application configuration, authentication, and middleware registration

## Important Considerations

- Use secure JWT keys in `appsettings.json`
- Ensure SQL Server connection string is configured correctly
- Roles such as `Admin` and `User` should be seeded or created before assignment
- Passwords should be hashed before storage

## Common Tasks

- Add new protected API endpoints
- Extend user registration with additional validation
- Implement event booking business rules
- Add unit and integration tests for controllers and services
- Fix authorization or token issues

## Build & Run

```bash
cd EventManagementAPI
dotnet run
```

The API typically runs at:
- `https://localhost:5001`
- `http://localhost:5000`

## Example Endpoints

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/values/public`
- `GET /api/values/user`
- `GET /api/values/admin`

## Notes for AI Assistance

When working with this repository, focus on the `Auth` and `Role` flow first, then inspect the repository and service layers for data consistency and security.
