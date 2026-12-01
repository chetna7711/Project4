# MemberApi — Member Details and Login Flow

An ASP.NET Core (.NET 10) Web API for member registration, JWT authentication, security-question password recovery, profile management, password change, and logout, backed by SQL Server via Entity Framework Core.

## Tech Stack
- ASP.NET Core Web API (Controllers) on .NET 10
- Entity Framework Core + SQL Server
- JWT Bearer Authentication (HS256)
- `BCrypt.Net-Next` for salted password and security answer hashing
- `FluentValidation` for request validation
- `xUnit` and `Moq` for unit tests

## Setup

### 1. Configure Connection String and JWT Key (User Secrets)
From `Project4\MemberApi`, store your SQL Server connection string and JWT signing key (at least 32 characters) in `user-secrets`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER_NAME;Database=MemberDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "ReplaceWithYourOwnStrongSecretKeyAtLeast32Chars!"
```

### 2. Create the Database
Install the EF Core CLI tool (if not already installed) and apply the `InitialCreate` migration from `Project4\MemberApi`:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update
```

### 3. Run the API
From `Project4\MemberApi`:

```powershell
dotnet run
```

Swagger UI is available in Development at:
- `http://localhost:5271/swagger`
- `https://localhost:7020/swagger` (with `--launch-profile https`)

### 4. Run Unit Tests
From `Project4`:

```powershell
dotnet test MemberApi.sln
```

## Endpoints

| # | Method & Path | Auth | Success | Error Codes | Description |
| --- | --- | --- | --- | --- | --- |
| 1 | `POST /api/members/register` | Public | `201` | `400`, `409` | Register a new member with address, education, and employment |
| 2 | `POST /api/auth/login` | Public | `200` | `400`, `401` | Authenticate and receive a 60-minute HS256 JWT token |
| 3 | `POST /api/auth/forgot-password` | Public | `200` | `400`, `404` | Validate registered email and return the security question |
| 4 | `POST /api/auth/verify-security-answer` | Public | `200` | `400` | Verify the security answer (stores nothing) |
| 5 | `POST /api/auth/reset-password` | Public | `200` | `400` | Re-verify security answer and reset password |
| 6 | `GET /api/members/me` | Bearer | `200` | `401`, `404` | View the logged-in member's profile |
| 7 | `PUT /api/members/me` | Bearer | `200` | `400`, `401`, `404` | Update profile and replace education/employment lists |
| 8 | `POST /api/members/me/change-password` | Bearer | `200` | `400`, `401` | Change password after verifying current password |
| 9 | `POST /api/auth/logout` | Bearer | `200` | `401` | Stateless logout (client discards token) |
