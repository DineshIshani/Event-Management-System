# Deployment & Configuration Guide

## Development Environment Setup

### Prerequisites
- .NET 8.0 SDK
- SQL Server 2019 or later (or LocalDB)
- Visual Studio 2022 or VS Code

### Initial Setup

1. **Clone/Open the Project**
   ```bash
   cd EventManagementAPI
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

3. **Build the Project**
   ```bash
   dotnet build
   ```

4. **Apply Database Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

## Configuration Files

### appsettings.json

Main configuration file with environment-independent settings.

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventManagementDB;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "JWT": {
    "Key": "YourSuperSecretKeyThatMustBeAtLeast32CharactersLong1234567890AB",
    "Issuer": "EventManagementAPI",
    "Audience": "EventManagementAPIUsers"
  }
}
```

### appsettings.Development.json

Development-specific settings (development only).

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Debug"
    }
  }
}
```

## Database Configuration

### SQL Server Connection Strings

**LocalDB** (Development):
```
Server=(localdb)\mssqllocaldb;Database=EventManagementDB;Trusted_Connection=true;TrustServerCertificate=true;
```

**SQL Server Express**:
```
Server=.\SQLEXPRESS;Database=EventManagementDB;User Id=sa;Password=YourPassword;Encrypt=false;
```

**Azure SQL Database**:
```
Server=tcp:your-server.database.windows.net,1433;Initial Catalog=EventManagementDB;Persist Security Info=False;User ID=your-username;Password=YourPassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

**On-Premises SQL Server**:
```
Server=YOUR_SERVER_IP;Database=EventManagementDB;User Id=sa;Password=YourPassword;
```

### Database Migrations

**Create Initial Database**:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Create New Migration After Model Changes**:
```bash
dotnet ef migrations add AddNewField
dotnet ef database update
```

**Revert Last Migration**:
```bash
dotnet ef migrations remove
```

**Script Generated SQL**:
```bash
dotnet ef migrations script > migration.sql
```

## Deployment Options

### 1. Self-Hosted (Windows/Linux)

**Publish the Application**:
```bash
dotnet publish -c Release -o ./publish
```

**Run Published Application**:
```bash
.\publish\EventManagementAPI.exe
```

### 2. Docker Deployment

**Create Dockerfile**:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 5000
EXPOSE 5001
ENTRYPOINT ["dotnet", "EventManagementAPI.dll"]
```

**Build Docker Image**:
```bash
docker build -t eventmanagementapi:latest .
```

**Run Docker Container**:
```bash
docker run -p 5001:5001 -e ConnectionStrings__DefaultConnection="Server=sql-server;Database=EventManagementDB;..." eventmanagementapi:latest
```

### 3. IIS Deployment (Windows)

1. **Publish Application**:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Install ASP.NET Core Runtime** on IIS server

3. **Copy files to IIS root directory** (e.g., C:\inetpub\wwwroot\eventapi)

4. **Create Application Pool** in IIS Manager

5. **Create Website** and bind to port 443 (HTTPS)

6. **Configure SSL certificate**

### 4. Azure App Service

1. **Publish to Azure**:
   ```bash
   dotnet publish -c Release
   ```

2. **Use Azure CLI**:
   ```bash
   az webapp deployment source config-zip \
     --resource-group myResourceGroup \
     --name myAppService \
     --src ./publish.zip
   ```

3. **Configure Application Settings** in Azure Portal

## Production Configuration

### Security Settings

1. **Enable HTTPS Only**
   ```json
   "https_port": 443
   ```

2. **Use Strong JWT Key**
   - Generate: `openssl rand -base64 32`
   - Minimum 32 characters

3. **Enable CORS** (if needed)
   ```csharp
   builder.Services.AddCors(options =>
   {
       options.AddDefaultPolicy(builder =>
       {
           builder.WithOrigins("https://yourdomain.com")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
       });
   });
   ```

4. **Rate Limiting** (add package):
   ```bash
   dotnet add package AspNetCore.RateLimit
   ```

### Logging Configuration

**Production Logging** (appsettings.json):
```json
"Logging": {
  "LogLevel": {
    "Default": "Warning",
    "Microsoft.AspNetCore": "Warning"
  },
  "Console": {
    "IncludeScopes": true
  }
}
```

### Performance Optimization

1. **Enable Response Compression**
   ```csharp
   builder.Services.AddResponseCompression(options =>
   {
       options.Providers.Add<GzipCompressionProvider>();
   });
   app.UseResponseCompression();
   ```

2. **Add Caching**
   ```csharp
   builder.Services.AddResponseCaching();
   app.UseResponseCaching();
   ```

3. **Connection Pooling**
   ```json
   "DefaultConnection": "Server=...;Min Pool Size=5;Max Pool Size=100;"
   ```

## Troubleshooting Deployment

### Issue: Database Migration Fails
```
Solution: 
1. Verify connection string
2. Check SQL Server is running
3. Run: dotnet ef database update
```

### Issue: SSL Certificate Error
```
Solution:
1. Use --insecure flag for testing
2. Install proper SSL certificate for production
3. Update appsettings.json URL
```

### Issue: Port Already in Use
```
Solution:
1. Kill process: netstat -ano | findstr :5001
2. taskkill /PID <PID> /F
```

### Issue: 401 Unauthorized on Protected Endpoints
```
Solution:
1. Verify JWT token is valid
2. Check token expiration (1 hour)
3. Ensure Authorization header format: "Bearer <token>"
```

## Monitoring

### Health Check Endpoint (Add to Program.cs)
```csharp
builder.Services.AddHealthChecks();
app.MapHealthChecks("/health");
```

### Logging Best Practices
- Use structured logging (Serilog)
- Log authentication events
- Monitor API response times
- Track error rates

## Backup & Recovery

**Database Backup**:
```sql
BACKUP DATABASE EventManagementDB 
TO DISK = 'C:\Backups\EventManagementDB.bak'
```

**Database Restore**:
```sql
RESTORE DATABASE EventManagementDB 
FROM DISK = 'C:\Backups\EventManagementDB.bak'
```

## Rollback Procedures

**Revert to Previous Migration**:
```bash
dotnet ef database update PreviousMigrationName
```

**Rollback Published Version**:
```bash
# Keep previous publish folder
# Re-deploy older publish files
```

## Maintenance

### Regular Tasks
- Monitor disk space
- Check database growth
- Review application logs
- Update security patches
- Backup databases

### Performance Tuning
- Analyze slow queries
- Add database indexes
- Optimize API endpoints
- Monitor memory usage
