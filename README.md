# Introduction

This repository contains the **.NET CIS API**, part of the CIS (Collaborative Idea System) capstone platform built at Jala University.

| Component | Tech | Responsibility |
|---|---|---|
| **cis-api-dotnet** | ASP.NET Core 9 (.NET 9) | Topics, Ideas, and Votes management |

# CIS API .NET (cis-api-dotnet)

An ASP.NET Core 9 Web API following Clean Architecture to manage Topics, Ideas, and Votes.

## Infrastructure Configuration

The API supports a dual-infrastructure setup (MySQL and MongoDB). You can switch between them without changing the code by modifying the `appsettings.json` or using environment variables.

### Database Provider
In `src/CIS.API/appsettings.json`, locate the `DatabaseProvider` property:
- `"MySQL"` (Default): Uses Entity Framework Core with MySQL.
- `"MongoDB"`: Uses MongoDB Driver with automatic collection creation.

```json
{
  "DatabaseProvider": "MySQL",
  ...
}
```

---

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
| `POST` | `/api/v1/topics` | **Yes** | Create a topic |
| `GET` | `/api/v1/topics/{id}` | No | Get topic by ID _(example)_ |
| `GET` | `/api/v1/ideas` | **Yes** | Get list of all active ideas |
| `GET` | `/api/v1/ideas/{id}` | *Yes* | Get idea by ID |
| `POST` | `/api/v1/ideas` | **Yes** | Create a new idea |
| `GET` | `/api/v1/votes/ideas/{ideaId}` | **Yes** | Get vote _(example)_ |
| `GET` | `/scalar/v1` | No | Scalar UI — interactive OpenAPI documentation and execution |
| `DELETE` | `/api/v1/ideas/{id}` | **Yes** | Soft-delete an idea (sets active = false) |
| `PUT` | `/api/v1/ideas/{id}` | **Yes** | Partially update an idea (title, description, topicId — all optional) |
| `POST` | `/api/v1/ideas/{ideaId}/vote` | **Yes** | Cast, retract or update a vote on an idea |
| `PUT` | `/api/v1/ideas/{ideaId}/vote` | **Yes** | Update an existing vote (creates if none exists) |
| `GET` | `/api/v1/ideas/most-voted` | **Yes** | Get ideas ranked by net score (popularity) |
| `GET` | `/api/v1/topics/top` | **Yes** | Get topics ranked by number of ideas |


### Pending implementation

| Method | URL | Auth required | Description |
|--------|-----|:---:|-------------|
| `PUT` | `/api/v1/topics/{id}` | **Yes** | Update a topic |
| `DELETE` | `/api/v1/topics/{id}` | **Yes** | Delete a topic |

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

## Configuration & Architecture

The application is configured primarily through `appsettings.json` and the `Program.cs` middleware pipeline.

### Application Configuration

The `src/CIS.API/appsettings.json` file contains the essential settings for the API:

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

- **CisDatabase**: MySQL connection string. Documentation and standard environments target port **3307**.
- **Jwt.Secret**: The symmetric key used to validate the signature of incoming JWT tokens. This **must** match the secret used by the Java Users API.
- **UsersApi.BaseUrl**: The URL of the Java-based microservice responsible for user management.

### Middleware Pipeline

The Request Processing Pipeline in `Program.cs` follows a specific order to ensure security and proper routing:

1.  **OpenAPI & Scalar**: `app.MapOpenApi()` and `app.MapScalarApiReference()` expose the interactive documentation at `/scalar/v1`.
2.  **HTTPS Redirection**: `app.UseHttpsRedirection()` ensures all traffic is encrypted.
3.  **Authentication**: `app.UseAuthentication()` identifies the user by validating the JWT token provided in the `Authorization` header.
4.  **Authorization**: `app.UseAuthorization()` verifies if the identified user has the required permissions to access the resource (e.g., checking for `[Authorize]` attributes on controllers).
5.  **Controller Mapping**: `app.MapControllers()` routes the request to the appropriate action.

### Security — JWT Authentication & Tokens

The API uses **JWT (JSON Web Tokens)** for stateless authentication.

- **Source**: Tokens are issued by the **Java Users API** (`POST /api/v1/auth/login`).
- **Authorization Header**: Clients must send the token as a Bearer token: `Authorization: Bearer <token>`.
- **Validation**: The .NET API validates the token's signature using the shared `Jwt.Secret`, checks the expiration (`exp`), and ensures it hasn't been tampered with.

### Idea Creation (JWT Integration)

The `POST /api/v1/ideas` endpoint allows authenticated users to create ideas.

- The `sub` claim from the JWT is mapped to `ClaimTypes.NameIdentifier`
- This value is extracted inside the controller:

var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
The extracted userId is used as the AuthorId when creating the idea
The idea is stored with:
- Title
- Description
- TopicId
- CreatedAt (UTC)
- Initial vote list (empty)

### Example Request

```bash
    
curl -X POST http://localhost:5229/api/v1/ideas \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "New Idea",
    "description": "Idea description",
    "topicId": 1
  }'    

```

### Example Response

```json
{
  "id": 1,
  "title": "New Idea",
  "description": "Idea description",
  "topicId": 1,
  "authorName": "user-id-from-token",
  "voteCount": 0,
  "createdAt": "2026-04-15T10:00:00Z"
}
```

### Topic Creation (JWT Integration)

The `POST /api/v1/topics` endpoint uses the authenticated user from the JWT token.

- The `sub` claim from the token is mapped to `ClaimTypes.NameIdentifier`
- This value is extracted inside the controller using:

```csharp
var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
````

* The extracted `userId` is used as the `AuthorId` when creating the topic
* No hardcoded values are used

### Example Request

```bash
curl -X POST http://localhost:5229/api/v1/topics \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "New Topic",
    "description": "Example description"
  }'
```

### Example Response

```json
{
  "id": 1,
  "title": "New Topic",
  "description": "Example description",
  "createdAt": "2026-04-14T02:28:18Z",
  "authorId": "user-id-from-token"
}
```

### Leaderboards & Ranking Logic

The API provides advanced discovery features through ranking endpoints:

#### 1. Most Voted Ideas (`GET /api/v1/ideas/most-voted`)
Displays a global ranking or a topic-specific ranking of ideas.
- **Ranking Criteria**: Descending order by **Net Score** (Positive Votes - Negative Votes).
- **Tie-breaking**: If scores are equal, the **most recently created** idea (CreatedAt) appears first. If timestamps match exactly, the **highest ID** takes priority.
- **Filtering**: Supports a `topicId` query parameter to filter the ranking.

#### 2. Top Topics (`GET /api/v1/topics/top`)
Displays topics that are generating the most engagement.
- **Ranking Criteria**: Descending order by the **total count of ideas** associated with each active topic.
- **Configurable Limit**: Use the `limit` query parameter (default 10) to control the number of results.
- **Navigation**: Users can select a topic from this list to explore its ideas.

---

### Database Population (Dummy Data)

For development and testing, you can populate the databases with dummy data using the standalone Python tool located in `db/population`.

1.  **Setup**: Navigate to `db/population` and install dependencies:
    ```bash
    python -m pip install mysql-connector-python pymongo python-dotenv faker
    ```
2.  **Run**: Configure the `.env` file and execute:
    ```bash
    python populate.py
    ```

> [!TIP]
> If your database migrations fail because tables already exist, run `python clean_db.py` from the project root to reset your MySQL database before running the migrations again.

For more details, see the [Population README](db/population/README.md).

---

### Database Connections

The API uses **Entity Framework Core (EF Core)** with the **Pomelo.EntityFrameworkCore.MySql** provider to connect to a shared MySQL database.

- **Code First**: The database schema is managed through C# migrations.
- **Detailed Instructions**: For a full guide on how to add migrations, update the database, and handle common issues, see the **[DATABASE_GUIDE.md](DATABASE_GUIDE.md)** at the root of the project.

### Deep Dive: Technical Implementation

This section explains how the components are wired together in the C# code.

#### 1. Accessing Configuration Variables
The application uses the `IConfiguration` service (built into `WebApplicationBuilder`) to access settings from `appsettings.json`.

*   **Database**: `var connectionString = builder.Configuration.GetConnectionString("CisDatabase");`
*   **Keys/Secrets**: `builder.Configuration["Jwt:Secret"]`
*   **External APIs**: `builder.Configuration["UsersApi:BaseUrl"]`

#### 2. Database Connection Setup
In `Program.cs`, the database is configured using the **Pomelo MySQL provider**:

```csharp
builder.Services.AddDbContext<CisDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
```
This registers `CisDbContext` in the Dependency Injection container, allowing it to be injected into repositories.

#### 3. JWT Middleware Configuration
Authentication is configured to expect a Bearer token in the header. The middleware validates the token's lifetime and its cryptographic signature:

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer = false, // Shared across microservices
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };
    });
```

#### 4. Accessing Token Data (Claims)
Once a request is authenticated, the middleware populates the `HttpContext.User` property (a `ClaimsPrincipal`). You can access user data (like the `UserId`) inside any Controller:

```csharp
// Example in VotesController.cs
var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
if (userId is null) return Unauthorized();
```
*   `ClaimTypes.NameIdentifier`: Maps to the `sub` (subject) claim in the JWT token issued by the Java API, containing the unique `UserId`.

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

## Generate Code Coverage Report

```powershell
# 1. Run tests and collect coverage data
dotnet test src/CIS.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# 2. Install report generator (only needed once)
dotnet tool install --global dotnet-reportgenerator-globaltool

# 3. Generate HTML report
reportgenerator -reports:"./coverage/**/coverage.cobertura.xml" -targetdir:"./coverage/report" -reporttypes:Html

# 4. Open the report
start coverage/report/index.html
```

### Frameworks

| Framework | Role |
|---|---|
| xUnit | Test runner |
| Moq | Mocking service dependencies |
| EF Core InMemory | In-memory DB for `HealthController` tests |
| coverlet | Code coverage data collection |
| ReportGenerator | HTML coverage report generation |

## Test Coverage

| Test class | Scenarios covered |
|---|---|
| `HealthControllerTests` | DB connected → 200 Healthy |
| `TopicsControllerTests` | Get by ID → 200, Not found → 404, Create valid → 201, Create unauthorized → 401, Get paginated → 200, Invalid params → 400, Get Top Topics → 200 |
| `IdeasControllerTests` | Get all → 200, Get by ID → 200, Not found → 404, Create valid → 201, Invalid model → 400, Claims extraction, Delete own → 200, Not found → 404, Not owner → 403, Get Most Voted → 200 |
| `VotesControllerTests` | Cast → 200/201, Retracted → 200, Updated → 200, Invalid value → 400, Idea not found → 404, Same value → 422 |

## Coverage Baseline (April 2026)

> Generated from **31 unit tests**. Run `dotnet test --collect` to get updated metrics.

| Layer | Class | Notes |
|---|---|---|
| `CIS.Application` | `VoteService` | Covered via controller mocks |
| `CIS.Application` | `IdeaService` | Covered via controller mocks |
| `CIS.Application` | `TopicService` | Covered via controller mocks |
| `CIS.API` | `VotesController` | Full endpoint coverage |
| `CIS.API` | `IdeasController` | Full endpoint coverage |
| `CIS.API` | `TopicsController` | Full endpoint coverage |
| `CIS.Infrastructure` | Repositories | Not covered — requires integration tests |
| `CIS.Domain` | Entities | No logic to unit test |

---

# Log of Changes
- **V1.0. March 2026**: Initial Version (StarCraft - Bryan Steven Gaitan Echeverry)