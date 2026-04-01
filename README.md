# Introduction

This repository contains the **.NET CIS API**, part of the CIS (Collaborative Idea System) capstone platform built at Jala University.

| Component | Tech | Responsibility |
|---|---|---|
| **cis-api-dotnet** | ASP.NET Core 9 (.NET 9) | Topics, Ideas, and Votes management |

# CIS API .NET (cis-api-dotnet)

An ASP.NET Core 9 Web API following Clean Architecture to manage Topics, Ideas, and Votes.

## Build and Run
```bash
dotnet build src/CIS.sln
dotnet run --project src/CIS.API/CIS.API.csproj
```

## Endpoints (Base Path: `/api/v1`)

Default port: `http://localhost:5229`

### Available

| Method | URL | Auth required | Description |
|--------|-----|:---:|-------------|
| `GET` | `/api/v1/health` | No | API & Database health check |
| `GET` | `/api/v1/topics/{id}` | No | Get topic by ID _(example)_ |
| `GET` | `/api/v1/ideas/{id}` | No | Get idea by ID _(example)_ |
| `GET` | `/api/v1/votes/ideas/{ideaId}` | **Yes** | Get vote _(example)_ |
| `GET` | `/scalar/v1` | No | Scalar UI — interactive OpenAPI documentation and execution |

### Pending implementation

| Method | URL | Auth required | Description |
|--------|-----|:---:|-------------|
| `POST` | `/api/v1/topics` | **Yes** | Create a topic |
| `PUT` | `/api/v1/topics/{id}` | **Yes** | Update a topic |
| `DELETE` | `/api/v1/topics/{id}` | **Yes** | Delete a topic |
| `POST` | `/api/v1/topics/{topicId}/ideas` | **Yes** | Create an idea under a topic |
| `PUT` | `/api/v1/ideas/{id}` | **Yes** | Update an idea |
| `DELETE` | `/api/v1/ideas/{id}` | **Yes** | Delete an idea |
| `POST` | `/api/v1/votes` | **Yes** | Cast a vote |
| `DELETE` | `/api/v1/votes/{id}` | **Yes** | Remove a vote |

> **How to authenticate:** call `POST /api/v1/auth/login` on the **Java Users API** to obtain a JWT token. In Scalar UI click the **Bearer** button at the top and paste the token — it will be sent automatically on all protected requests.

## Security — JWT Authentication

All `POST`, `PUT`, and `DELETE` requests require a valid `Authorization` header:

```
Authorization: Bearer <token>
```

The token is obtained from the **CIS Java API** (`POST /api/v1/auth/login`).

### Validation flow

```
Client → .NET API (JwtAuthMiddleware)
           ↓  validates JWT signature & expiry
           ↓  checks user exists and is active  →  Java Users API
        ✓ proceed  /  401 Unauthorized  /  403 Forbidden
```

### Error responses

| HTTP | Cause |
|------|-------|
| `401` | Missing / invalid / expired token |
| `403` | Token valid but user account is inactive |

## Configuration

`src/CIS.API/appsettings.json` contains the sections to configure:

```json
{
  "ConnectionStrings": {
    "CisDatabase": "Server=...;Port=...;Database=sd3;User=...;Password=..."
  },
  "Jwt": {
    "Secret": "<same secret as the Java API>"
  },
  "UsersApi": {
    "BaseUrl": "http://localhost:8080"
  }
}
```

- **CisDatabase** — shared MySQL database (Topics, Ideas, Votes tables)
- **Jwt.Secret** — must match `jwt.secret` in the Java API's `application.properties`
- **UsersApi.BaseUrl** — base URL of the Java Users API used to validate tokens

## Project Structure

```
src/
├── CIS.Domain/           # Entities (Topic, Idea, Vote, User) + Repository interfaces
├── CIS.Application/      # DTOs + Service interfaces + Service skeletons
├── CIS.Infrastructure/   # EF Core DbContext (MySQL/Pomelo) + Repository skeletons
└── CIS.API/              # Controllers + JWT auth + DI wiring
```

> The repository pattern decouples data access from business logic. Migrating from MySQL to MongoDB only requires new `IRepository` implementations in `CIS.Infrastructure` — no other layer changes.

---

# Testing & Code Coverage

## CIS API .NET (cis-api-dotnet)

### Run Tests
```bash
dotnet test src/CIS.sln
```

### Frameworks

| Framework | Role |
|---|---|
| xUnit | Test runner |
| Moq | Mocking service dependencies |
| EF Core InMemory | In-memory DB for `HealthController` tests |

### Test coverage

| Test class | Scenarios covered |
|---|---|
| `HealthControllerTests` | DB connected → 200 Healthy |
| `TopicsControllerTests` | Found → 200 OK, Not found → 404 |
| `IdeasControllerTests` | Found → 200 OK, Not found → 404 |
| `VotesControllerTests` | Found → 200 OK, Not found → 404 |

> These are skeleton tests following the example method pattern. Full coverage will be added as the business logic is implemented.

---

# Log of Changes
- **V1.0. March 2026**: Initial Version (StarCraft - Bryan Steven Gaitan Echeverry)