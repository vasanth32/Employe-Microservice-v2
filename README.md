# Employee-Microservice-v2

A microservices-based Employee Skill Management System built with .NET 8, using SQL Server for all data operations.

## Architecture

This project consists of 5 microservices:
- **ApiGateway** - Reverse proxy and API gateway with JWT authentication
- **AuthService** - User authentication and JWT token generation
- **EmployeeService** - Employee CRUD operations
- **SkillService** - Skill and employee skill rating management
- **SearchService** - Search functionality using SQL Server

## Key Features

- ✅ Microservices architecture with API Gateway
- ✅ JWT-based authentication
- ✅ SQL Server for all data storage (no external dependencies)
- ✅ HTTP-based service communication
- ✅ Swagger UI for API documentation
- ✅ Structured logging with Serilog

## Prerequisites

1. **.NET 8 SDK** - Install from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
2. **SQL Server** - Local SQL Server instance (Express or Developer edition)
3. **Visual Studio 2022** or **VS Code** (optional, for IDE support)

## Quick Start

### 1. Configure SQL Server Connection Strings

Update connection strings in each service's `appsettings.json` with your SQL Server instance name.

### 2. Run Database Migrations

```powershell
dotnet ef database update --project AuthService
dotnet ef database update --project EmployeeService
dotnet ef database update --project SkillService
dotnet ef database update --project SearchService
```

### 3. Run All Services

**Option A: Use PowerShell Script (Recommended)**
```powershell
.\run-all-services.ps1
```

**Option B: Manual (5 terminal windows)**
```powershell
# Terminal 1 - AuthService
cd AuthService
dotnet run

# Terminal 2 - SearchService
cd SearchService
dotnet run

# Terminal 3 - EmployeeService
cd EmployeeService
dotnet run

# Terminal 4 - SkillService
cd SkillService
dotnet run

# Terminal 5 - ApiGateway
cd ApiGateway
dotnet run
```

## Service Ports

| Service | HTTP Port | Swagger URL |
|---------|-----------|-------------|
| ApiGateway | 5112 | http://localhost:5112/swagger |
| AuthService | 5163 | http://localhost:5163/swagger |
| EmployeeService | 5110 | http://localhost:5110/swagger |
| SkillService | 5212 | http://localhost:5212/swagger |
| SearchService | 5234 | http://localhost:5234/swagger |

## Testing

1. Import Postman collection: `Postman/v2ApiGateway_Collection.json`
2. Set `gatewayUrl` variable to: `http://localhost:5112`
3. Start testing:
   - Register user: `POST /auth/register`
   - Login: `POST /auth/login` (token auto-saved)
   - Create employee: `POST /employee`
   - Create skill: `POST /skills`
   - Rate skill: `POST /skills/employees/{employeeId}/skills`
   - Search: `GET /search?skill=C#`

## Project Structure

```
Employee-microservices/
├── ApiGateway/          # API Gateway service
├── AuthService/         # Authentication service
├── EmployeeService/     # Employee management service
├── SkillService/        # Skill management service
├── SearchService/       # Search service
├── SharedModels/        # Shared models and events
├── Postman/             # Postman collection for testing
└── QUICK_START.md       # Detailed setup guide
```

## Technology Stack

- **.NET 8** - Framework
- **SQL Server** - Database
- **Entity Framework Core** - ORM
- **YARP** - Reverse proxy for API Gateway
- **JWT** - Authentication
- **Serilog** - Logging
- **Swagger** - API documentation

## Documentation

- See `QUICK_START.md` for detailed setup and troubleshooting guide

## License

This project is for demonstration purposes.
