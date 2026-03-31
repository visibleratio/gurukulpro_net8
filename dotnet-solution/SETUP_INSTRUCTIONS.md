# GurukulPro ERP — .NET 8 Setup Instructions

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (v8.0 or later)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (17.8+) **or** [VS Code](https://code.visualstudio.com/) with C# Dev Kit extension
- [Git](https://git-scm.com/)

---

## Project Structure

```
dotnet-solution/
├── GurukulPro.sln / GurukulPro.slnx   ← Solution file
├── GurukulPro.Domain/                  ← Entity models (no dependencies)
├── GurukulPro.Application/             ← Business logic, DTOs, service interfaces
├── GurukulPro.Infrastructure/          ← EF Core, repositories, migrations
├── GurukulPro.API/                     ← ASP.NET Core Web API (runs on port 5000)
└── GurukulPro.BlazorClient/            ← Blazor WebAssembly frontend (runs on port 5001)
```

---

## Quick Start

### 1. Clone & Navigate

```bash
git clone <repo-url>
cd dotnet-solution
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Configure Environment Variables

The API uses `appsettings.json` for configuration. For production, override using environment variables or user secrets.

**Development (`GurukulPro.API/appsettings.Development.json`):**
```json
{
  "Jwt": {
    "Secret": "YOUR-SUPER-SECRET-KEY-MINIMUM-32-CHARACTERS",
    "Issuer": "GurukulPro",
    "Audience": "GurukulPro",
    "ExpiryInMinutes": 1440
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=gurukulpro.db"
  }
}
```

**Environment Variable Overrides (for production):**
```bash
export ConnectionStrings__DefaultConnection="Server=...;Database=GurukulPro;..."
export Jwt__Secret="your-production-secret-minimum-32-chars"
```

> ⚠️ **Security Note:** Change the JWT secret before deploying. Use at least 32 random characters.

### 4. Apply Database Migrations

```bash
cd GurukulPro.API
dotnet ef database update --project ../GurukulPro.Infrastructure
```

This creates a SQLite database (`gurukulpro.db`) in the API project folder.

### 5. Run the API

```bash
cd GurukulPro.API
dotnet run
```

API will be available at:
- **HTTP:** `http://localhost:5000`
- **HTTPS:** `https://localhost:5001`
- **Swagger UI:** `https://localhost:5001/swagger`

### 6. Run the Blazor Client

In a new terminal:

```bash
cd GurukulPro.BlazorClient
dotnet run
```

Blazor app will be available at: `http://localhost:5002`

> The Blazor app is pre-configured to call the API at `http://localhost:5000`. To change this, edit `GurukulPro.BlazorClient/wwwroot/appsettings.json`.

---

## Running Both Together

You can use `dotnet run` in two separate terminal windows, or configure Visual Studio to run multiple startup projects.

**In Visual Studio:**
1. Right-click Solution → Properties → Multiple startup projects
2. Set both `GurukulPro.API` and `GurukulPro.BlazorClient` to "Start"

---

## First-Time Login

After running the app, register a new school at `/signup`.

Or use the API directly:

```bash
# Register a school
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"schoolName":"Demo School","adminEmail":"admin@demo.com","adminPassword":"Admin123!","adminName":"Admin User"}'

# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@demo.com","password":"Admin123!"}'
```

---

## Switching to SQL Server

The default database is **SQLite** (zero-config). To use **SQL Server**:

1. Install the SQL Server package:
   ```bash
   dotnet add GurukulPro.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
   ```

2. Update `GurukulPro.Infrastructure/DependencyInjection.cs`:
   ```csharp
   // Replace:
   options.UseSqlite(connectionString);
   // With:
   options.UseSqlServer(connectionString);
   ```

3. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=GurukulPro;Trusted_Connection=True;"
   }
   ```

4. Re-run migrations:
   ```bash
   dotnet ef migrations add SqlServerMigration --project GurukulPro.Infrastructure
   dotnet ef database update --project GurukulPro.Infrastructure
   ```

---

## API Documentation (Swagger)

All endpoints are documented in Swagger UI at `https://localhost:5001/swagger`.

To authenticate in Swagger:
1. Call `POST /api/auth/login` to get a JWT token
2. Click "Authorize" button → enter `Bearer <your-token>`
3. All protected endpoints will use this token

---

## Running Tests

```bash
dotnet test
```

---

## Build for Production

```bash
# Build API
dotnet publish GurukulPro.API -c Release -o ./publish/api

# Build Blazor client
dotnet publish GurukulPro.BlazorClient -c Release -o ./publish/blazor
```

---

## Environment Variables Reference

| Variable | Description | Default |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | Database connection string | SQLite `gurukulpro.db` |
| `Jwt__Secret` | JWT signing secret (min 32 chars) | Dev key in appsettings |
| `Jwt__Issuer` | JWT issuer | `GurukulPro` |
| `Jwt__Audience` | JWT audience | `GurukulPro` |
| `Jwt__ExpiryInMinutes` | Token expiry | `1440` (24h) |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Development` |
| `ASPNETCORE_URLS` | API listen URLs | `http://localhost:5000` |
| `AllowedOrigins` | CORS allowed origins | `http://localhost:5002` |

---

## Deployment

### Docker (recommended)

Create a `Dockerfile` in `GurukulPro.API/`:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore GurukulPro.API/GurukulPro.API.csproj
RUN dotnet publish GurukulPro.API/GurukulPro.API.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GurukulPro.API.dll"]
```

### Azure App Service

1. Push to GitHub
2. Create Azure App Service (Linux, .NET 8)
3. Configure deployment from GitHub Actions or manual zip deploy
4. Set environment variables in App Service Configuration
