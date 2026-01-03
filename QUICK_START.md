# Quick Start Guide - Running All Services

This guide explains how to run all microservices locally without Docker, RabbitMQ, Elasticsearch, or Kubernetes.

## Prerequisites

1. **.NET 8 SDK** - Install from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
2. **SQL Server** - Local SQL Server instance (Express or Developer edition)
3. **Visual Studio 2022** or **VS Code** (optional, for IDE support)

## Service Ports

| Service | HTTP Port | HTTPS Port | Swagger URL |
|---------|-----------|------------|-------------|
| ApiGateway | 5112 | 7014 | http://localhost:5112/swagger |
| AuthService | 5163 | 7075 | http://localhost:5163/swagger |
| EmployeeService | 5110 | 7059 | http://localhost:5110/swagger |
| SkillService | 5212 | 7279 | http://localhost:5212/swagger |
| SearchService | 5234 | 7009 | http://localhost:5234/swagger |

## Step 1: Configure SQL Server Connection Strings

Update the connection strings in each service's `appsettings.json`:

### AuthService/appsettings.json
```json
{
  "ConnectionStrings": {
    "AuthDatabase": "Server=YOUR_SERVER_NAME;Database=AuthServiceDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

### EmployeeService/appsettings.json
```json
{
  "ConnectionStrings": {
    "EmployeeDatabase": "Server=YOUR_SERVER_NAME;Database=EmployeeServiceDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  },
  "SearchService": {
    "BaseUrl": "http://localhost:5234"
  }
}
```

### SkillService/appsettings.json
```json
{
  "ConnectionStrings": {
    "SkillDatabase": "Server=YOUR_SERVER_NAME;Database=SkillServiceDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  },
  "SearchService": {
    "BaseUrl": "http://localhost:5234"
  }
}
```

### SearchService/appsettings.json
```json
{
  "ConnectionStrings": {
    "SearchDatabase": "Server=YOUR_SERVER_NAME;Database=SearchServiceDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

**Replace `YOUR_SERVER_NAME` with your SQL Server instance name** (e.g., `localhost`, `localhost\\SQLEXPRESS`, `VASANTH\\SQLEXPRESS`)

## Step 2: Run Database Migrations

Run migrations for each service to create the databases:

```powershell
# AuthService
dotnet ef database update --project AuthService

# EmployeeService
dotnet ef database update --project EmployeeService

# SkillService
dotnet ef database update --project SkillService

# SearchService
dotnet ef database update --project SearchService
```

## Step 3: Run All Services

You have several options to run the services:

### Option A: Run Each Service in Separate Terminal Windows (Recommended)

Open 5 separate terminal windows and run:

**Terminal 1 - AuthService:**
```powershell
cd AuthService
dotnet run
```

**Terminal 2 - EmployeeService:**
```powershell
cd EmployeeService
dotnet run
```

**Terminal 3 - SkillService:**
```powershell
cd SkillService
dotnet run
```

**Terminal 4 - SearchService:**
```powershell
cd SearchService
dotnet run
```

**Terminal 5 - ApiGateway:**
```powershell
cd ApiGateway
dotnet run
```

### Option B: Use the PowerShell Script (Windows)

A PowerShell script `run-all-services.ps1` is provided to run all services in separate windows automatically.

```powershell
.\run-all-services.ps1
```

### Option C: Use Visual Studio

1. Open `EmployeeSkillPoc.sln` in Visual Studio
2. Right-click the solution → Properties
3. Set "Multiple startup projects"
4. Select all services: `ApiGateway`, `AuthService`, `EmployeeService`, `SkillService`, `SearchService`
5. Press F5 to run all services

## Step 4: Verify Services Are Running

Check each service's Swagger UI:

- **ApiGateway**: http://localhost:5112/swagger
- **AuthService**: http://localhost:5163/swagger
- **EmployeeService**: http://localhost:5110/swagger
- **SkillService**: http://localhost:5212/swagger
- **SearchService**: http://localhost:5234/swagger

## Step 5: Test with Postman

1. Import the Postman collection: `Postman/v2ApiGateway_Collection.json`
2. Set the `gatewayUrl` variable to: `http://localhost:5112`
3. Start testing:
   - Register a user: `POST /auth/register`
   - Login: `POST /auth/login` (token is auto-saved)
   - Create employee: `POST /employee`
   - Create skill: `POST /skills`
   - Rate skill: `POST /skills/employees/{employeeId}/skills`
   - Search: `GET /search?skill=C#`

## Architecture Overview

```
┌─────────────┐
│ ApiGateway  │ (Port 5112)
│             │
└──────┬──────┘
       │
       ├───► AuthService (Port 5163)
       │
       ├───► EmployeeService (Port 5110) ──HTTP──► SearchService (Port 5234)
       │
       ├───► SkillService (Port 5212) ────HTTP──► SearchService (Port 5234)
       │
       └───► SearchService (Port 5234)
```

**Key Points:**
- All services use SQL Server databases
- EmployeeService and SkillService sync data to SearchService via HTTP
- No RabbitMQ, Elasticsearch, Docker, or Kubernetes required
- ApiGateway routes all requests and handles JWT authentication

## Troubleshooting

### Port Already in Use
If a port is already in use, you can:
1. Change the port in the service's `launchSettings.json`
2. Stop the process using that port:
   ```powershell
   netstat -ano | findstr :PORT_NUMBER
   taskkill /PID <PID> /F
   ```

### Database Connection Issues
- Verify SQL Server is running
- Check connection string format
- Ensure SQL Server allows TCP/IP connections
- Try using `localhost` instead of server name

### SearchService Not Syncing
- Verify SearchService is running on port 5234
- Check `SearchService:BaseUrl` in EmployeeService and SkillService appsettings
- Check service logs for HTTP errors

### SSL Certificate Errors
- Services use HTTPS by default
- You may need to trust the development certificates:
  ```powershell
  dotnet dev-certs https --trust
  ```

## Service Dependencies

**Start Order (Recommended):**
1. AuthService (no dependencies)
2. SearchService (no dependencies)
3. EmployeeService (depends on SearchService for syncing)
4. SkillService (depends on SearchService for syncing)
5. ApiGateway (depends on all services)

**Note:** Services can start in any order, but SearchService should be running before EmployeeService or SkillService try to sync data.

## Next Steps

- Review service logs in the `Logs/` folder of each service
- Check Swagger UI for API documentation
- Use Postman collection for comprehensive testing
- Monitor SQL Server databases to see data being created

