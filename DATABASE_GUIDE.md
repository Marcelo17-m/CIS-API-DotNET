# Database Management Guide

This guide describes how to manage the database schema and migrations for the CIS API project using Entity Framework Core.

## Configuration

The database connection string is located in `src/CIS.API/appsettings.json`. For documentation and standard environments, we use port **3307**.

**Connection String Example:**
```json
"ConnectionStrings": {
  "CisDatabase": "Server=localhost;Port=3307;Database=sd3;User=root;Password=sd5;"
}
```

## Prerequisites

Ensure you have the EF Core tools installed globally:
```powershell
dotnet tool install --global dotnet-ef
```

## Common Commands

All commands should be executed from the `src` directory.

### 1. Add a New Migration
When you modify the entities in `CIS.Domain`, create a new migration to reflect those changes:
```powershell
dotnet ef migrations add NameMigration --project CIS.Infrastructure --startup-project CIS.API --output-dir Persistence/Migrations
```

### 2. Update the Database
Apply pending migrations to your local database:
```powershell
dotnet ef database update --project CIS.Infrastructure --startup-project CIS.API
```

### 3. Remove the Last Migration
If you haven't applied the migration yet and want to delete it:
```powershell
dotnet ef migrations remove --project CIS.Infrastructure --startup-project CIS.API
```

### 4. Create a SQL Script
If you need to generate a SQL script for manual execution:
```powershell
dotnet ef migrations script --project CIS.Infrastructure --startup-project CIS.API
```

## Code First Approach

1.  Modify/Create entities in `CIS.Domain/Entities`.
2.  Register them in `CisDbContext` if necessary.
3.  Run the **Add Migration** command.
4.  Run the **Update Database** command.

## Troubleshooting

*   **Table already exists**: If you are baselining an existing database, you might need to create an initial migration and manually mark it as applied in the `__efmigrationshistory` table.
*   **Connection issues**: Verify that your MySQL server is running on the specified port (default 3307) and that the credentials are correct.
