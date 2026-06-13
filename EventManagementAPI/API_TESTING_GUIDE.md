# API Testing Guide

This guide provides step-by-step instructions to test the Event Management API.

## Prerequisites

- API running at `https://localhost:5001`
- Postman, curl, or Thunder Client installed
- Swagger UI accessible at `https://localhost:5001/swagger`

## Test Scenarios

### Scenario 1: User Registration & Login

#### Step 1: Register a New User

**Endpoint**: `POST /api/auth/register`

**Headers**:
```
Content-Type: application/json
```

**Body**:
```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!",
  "roleName": "User"
}
```

**Expected Response** (200 OK):
```json
{
  "message": "User registered successfully"
}
```

#### Step 2: Try to Register Same User Again

**Expected Response** (400 Bad Request):
```json
{
  "message": "Username or Email already exists"
}
```

#### Step 3: Login with Registered User

**Endpoint**: `POST /api/auth/login`

**Headers**:
```
Content-Type: application/json
```

**Body**:
```json
{
  "username": "john_doe",
  "password": "SecurePassword123!"
}
```

**Expected Response** (200 OK):
```json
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

**Save the token** for next steps.

#### Step 4: Login with Wrong Password

**Body**:
```json
{
  "username": "john_doe",
  "password": "WrongPassword123!"
}
```

**Expected Response** (401 Unauthorized):
```json
{
  "message": "Invalid username or password"
}
```

### Scenario 2: Role-Based Access Control

#### Step 5: Access Public Endpoint (No Authorization)

**Endpoint**: `GET /api/values/public`

**Expected Response** (200 OK):
```json
{
  "message": "This is a public endpoint"
}
```

#### Step 6: Access User Endpoint with Token

**Endpoint**: `GET /api/values/user`

**Headers**:
```
Authorization: Bearer <token_from_login>
```

**Expected Response** (200 OK):
```json
{
  "message": "Hello john_doe, this is a user endpoint"
}
```

#### Step 7: Try to Access User Endpoint Without Token

**Expected Response** (401 Unauthorized):
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "traceId": "..."
}
```

#### Step 8: Try to Access Admin Endpoint with User Token

**Endpoint**: `GET /api/values/admin`

**Headers**:
```
Authorization: Bearer <user_token>
```

**Expected Response** (403 Forbidden):
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Forbidden",
  "status": 403,
  "traceId": "..."
}
```

### Scenario 3: Admin User Testing

#### Step 9: Register Admin User

**Endpoint**: `POST /api/auth/register`

**Body**:
```json
{
  "username": "admin_user",
  "email": "admin@example.com",
  "password": "AdminPassword123!",
  "roleName": "Admin"
}
```

#### Step 10: Login as Admin

**Endpoint**: `POST /api/auth/login`

**Body**:
```json
{
  "username": "admin_user",
  "password": "AdminPassword123!"
}
```

**Save the admin token**.

#### Step 11: Access Admin Endpoint with Admin Token

**Endpoint**: `GET /api/values/admin`

**Headers**:
```
Authorization: Bearer <admin_token>
```

**Expected Response** (200 OK):
```json
{
  "message": "This is an admin endpoint"
}
```

## Common Error Responses

### 400 Bad Request
- Invalid JSON format
- Missing required fields
- Username/Email already exists

### 401 Unauthorized
- Missing Authorization header
- Invalid or expired token
- Incorrect credentials

### 403 Forbidden
- User doesn't have required role for endpoint

### 500 Internal Server Error
- Database connection error
- Server-side exception

## cURL Commands Reference

### Register User
```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  --insecure \
  -d '{
    "username": "testuser",
    "email": "test@example.com",
    "password": "Test@123456",
    "roleName": "User"
  }'
```

### Login
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  --insecure \
  -d '{
    "username": "testuser",
    "password": "Test@123456"
  }'
```

### Access User Endpoint
```bash
curl -X GET "https://localhost:5001/api/values/user" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  --insecure
```

### Access Public Endpoint
```bash
curl -X GET "https://localhost:5001/api/values/public" \
  --insecure
```

## Postman Collection

You can import this collection into Postman:

1. Create a new collection named "Event Management API"
2. Add the following requests:
   - POST Register User
   - POST Login
   - GET Public Endpoint
   - GET User Endpoint
   - GET Admin Endpoint

Set a Postman environment variable `base_url` = `https://localhost:5001`

## Swagger UI Testing

1. Navigate to `https://localhost:5001/swagger`
2. Click "Authorize" button
3. Enter token as: `Bearer <your_token>`
4. Try different endpoints directly from Swagger UI

## Debugging Tips

- Check API logs for detailed error messages
- Verify JWT token expiration (1 hour from login)
- Ensure database migrations are applied
- Verify SQL Server connection string
- Check Windows Event Viewer for connection errors
