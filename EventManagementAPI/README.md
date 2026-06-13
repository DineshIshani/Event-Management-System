# Event Management API

A complete **.NET 8 Web API** with **User Registration & Login**, **JWT Authentication**, and **Role-Based Authorization** using **SQL Server**.

## Features

✅ User Registration with role assignment  
✅ Login with JWT token generation  
✅ Role-based access control (Admin, User)  
✅ Secure password hashing  
✅ Entity Framework Core with SQL Server  
✅ Swagger/OpenAPI documentation  
✅ Automatic database migrations  

## Project Structure

```
EventManagementAPI/
├── Models/                    # Data models
│   ├── User.cs
│   ├── Role.cs
│   ├── RegisterRequest.cs
│   ├── LoginRequest.cs
│   └── LoginResponse.cs
├── Data/                      # Database context
│   └── ApplicationDbContext.cs
├── Repositories/              # Data access layer
│   ├── IUserRepository.cs
│   ├── UserRepository.cs
│   ├── IRoleRepository.cs
│   └── RoleRepository.cs
├── Services/                  # Business logic
│   ├── AuthService.cs
│   ├── JwtTokenService.cs
│   └── Interfaces
├── Controllers/               # API endpoints
│   ├── AuthController.cs
│   └── ValuesController.cs
├── Migrations/                # Database migrations
├── Program.cs                 # Application configuration
├── appsettings.json          # Configuration settings
└── EventManagementAPI.csproj # Project file
```

## Prerequisites

- **.NET 8.0 SDK** or later
- **SQL Server** (LocalDB or full SQL Server)
- **Visual Studio** or **VS Code** with C# extension

## Setup Instructions

### 1. Update Database Connection String

Edit `appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=EventManagementDB;User Id=sa;Password=YourPassword;"
}
```

For **LocalDB**:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventManagementDB;Trusted_Connection=true;TrustServerCertificate=true;"
```

### 2. Update JWT Secret Key

In `appsettings.json`, replace the JWT key with a secure key (minimum 32 characters):

```json
"JWT": {
  "Key": "YourSuperSecretKeyThatMustBeAtLeast32CharactersLong1234567890AB",
  "Issuer": "EventManagementAPI",
  "Audience": "EventManagementAPIUsers"
}
```

### 3. Run the Application

```bash
cd EventManagementAPI
dotnet run
```

The API will start at `https://localhost:5001` (HTTPS) or `http://localhost:5000` (HTTP).

### 4. Access Swagger Documentation

Open your browser and navigate to:
```
https://localhost:5001/swagger/index.html
```

## API Endpoints

### Authentication Endpoints

#### Register User
```
POST /api/auth/register
Content-Type: application/json

{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!",
  "roleName": "User"
}

Response:
{
  "message": "User registered successfully"
}
```

#### Login
```
POST /api/auth/login
Content-Type: application/json

{
  "username": "john_doe",
  "password": "SecurePassword123!"
}

Response:
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "username": "john_doe",
    "email": "john@example.com",
    "roleId": 2,
    "role": {
      "id": 2,
      "name": "User"
    }
  }
}
```

### Protected Endpoints

#### Public Endpoint
```
GET /api/values/public
```

#### User Endpoint (Requires User or Admin Role)
```
GET /api/values/user
Authorization: Bearer <token>
```

#### Admin Endpoint (Requires Admin Role)
```
GET /api/values/admin
Authorization: Bearer <token>
```

## Testing the API

### 1. Register a New User

```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "email": "test@example.com",
    "password": "Test@123456",
    "roleName": "User"
  }'
```

### 2. Login and Get Token

```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "username": "testuser",
    "password": "Test@123456"
  }'
```

Copy the `token` from the response.

### 3. Access Protected Endpoint

```bash
curl -X GET "https://localhost:5001/api/values/user" \
  -H "Authorization: Bearer <your_token_here>"
```

### 4. Try Admin Endpoint (Will Fail if User)

```bash
curl -X GET "https://localhost:5001/api/values/admin" \
  -H "Authorization: Bearer <your_token_here>"
```

Response: `403 Forbidden` (unless user has Admin role)

## Default Roles

- **Admin** - Full access to all endpoints
- **User** - Access to user-level endpoints only

## Database Migrations

### Apply Migrations
```bash
dotnet ef database update
```

### Create New Migration
```bash
dotnet ef migrations add MigrationName
```

### Undo Last Migration
```bash
dotnet ef database update PreviousMigrationName
```

## Authentication & Authorization

### JWT Token Structure

The JWT token includes the following claims:
- `NameIdentifier`: User ID
- `Name`: Username
- `Email`: User email
- `Role`: User role (Admin or User)

### Token Expiration

Tokens expire after **1 hour**. Users must login again to get a new token.

## Security Considerations

1. **Password Hashing**: Passwords are hashed using SHA256
2. **SSL/TLS**: Always use HTTPS in production
3. **Secret Key**: Keep JWT secret key secure and unique
4. **Token Validation**: Tokens are validated on every request

## Troubleshooting

### Database Connection Error
```
Error: Cannot open database "EventManagementDB"
```
**Solution**: Ensure SQL Server is running and connection string is correct.

### JWT Configuration Error
```
Error: JWT:Key is not configured
```
**Solution**: Verify `appsettings.json` has JWT configuration.

### Unauthorized Access
```
401 Unauthorized
```
**Solution**: Ensure you're sending a valid JWT token in the Authorization header.

## NuGet Packages

- Microsoft.AspNetCore.Authentication.JwtBearer 8.0.7
- Microsoft.EntityFrameworkCore.SqlServer 8.0.7
- Microsoft.EntityFrameworkCore.Tools 8.0.7
- System.IdentityModel.Tokens.Jwt 8.19.1
- Microsoft.IdentityModel.Tokens 8.19.1

## Future Enhancements

- [ ] Refresh token implementation
- [ ] Multi-factor authentication (MFA)
- [ ] User profile management
- [ ] Email verification
- [ ] Password reset functionality
- [ ] Rate limiting
- [ ] API versioning
- [ ] Unit tests and integration tests

## License

This project is open-source and available for educational and commercial use.

## Support

For issues or questions, please create an issue in the repository or contact the development team.
