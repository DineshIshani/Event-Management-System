# ⚡ Quick Start Guide

## 🚀 Start the API in 30 Seconds

### Option 1: Command Line

```bash
cd c:\D-Drive\2026\Event Management System\EventManagementAPI
dotnet run
```

✅ API runs at: **https://localhost:5001**  
✅ Swagger UI: **https://localhost:5001/swagger**

### Option 2: Visual Studio

1. Open `EventManagementAPI.sln`
2. Press **F5** or **Debug → Start Debugging**
3. Browser opens with Swagger UI

---

## 🧪 Test the API (Copy & Paste)

### 1. Register User
```bash
curl -X POST "https://localhost:5001/api/auth/register" \
  -H "Content-Type: application/json" \
  --insecure \
  -d "{\"username\":\"testuser\",\"email\":\"test@example.com\",\"password\":\"Test123!\",\"roleName\":\"User\"}"
```

### 2. Login
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  --insecure \
  -d "{\"username\":\"testuser\",\"password\":\"Test123!\"}"
```

**Save the "token" from response**

### 3. Test Protected Endpoint
```bash
curl -X GET "https://localhost:5001/api/values/user" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  --insecure
```

---

## 📖 Full Documentation

| Document | Purpose |
|----------|---------|
| **README.md** | Complete feature guide |
| **API_TESTING_GUIDE.md** | Detailed testing scenarios |
| **DEPLOYMENT_GUIDE.md** | Production deployment |
| **PROJECT_SUMMARY.md** | Project overview |
| **COMPLETION_REPORT.md** | Project status report |

---

## ⚙️ Configuration

Edit `appsettings.json` if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventManagementDB;..."
  },
  "JWT": {
    "Key": "YourSuperSecretKeyThatMustBeAtLeast32CharactersLong",
    "Issuer": "EventManagementAPI",
    "Audience": "EventManagementAPIUsers"
  }
}
```

---

## 🔑 Key Endpoints

```
POST   /api/auth/register              Register user
POST   /api/auth/login                 Login & get token
GET    /api/values/public              No auth needed
GET    /api/values/user                Requires User role
GET    /api/values/admin               Requires Admin role
```

---

## ✨ Features

✅ User Registration  
✅ JWT Authentication  
✅ Role-Based Authorization (Admin/User)  
✅ SQL Server Database  
✅ Swagger API Documentation  
✅ Password Security  

---

## 🆘 Troubleshooting

| Issue | Solution |
|-------|----------|
| **Database Error** | Check connection string in appsettings.json |
| **Port in Use** | Change port in launchSettings.json |
| **401 Unauthorized** | Verify Authorization header format: `Bearer <token>` |
| **JWT Config Missing** | Ensure JWT settings in appsettings.json |

---

## 📞 Quick Links

- **Local API**: https://localhost:5001
- **Swagger UI**: https://localhost:5001/swagger
- **.NET Docs**: https://docs.microsoft.com/dotnet
- **JWT Info**: https://jwt.io

---

**That's it! Your API is ready to use.** 🎉

Start with: `dotnet run`
