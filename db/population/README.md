# Database Population Tool

This directory contains standalone scripts to populate both MySQL and MongoDB databases with dummy data for development and testing.

## Prerequisites

- **Python 3.x**
- **pip** (Python package manager)
- **.NET SDK** (with `dotnet-ef` tool installed)

## Setup

1. Install the required Python libraries:
   ```bash
   python -m pip install mysql-connector-python pymongo python-dotenv faker bcrypt
   ```

2. Ensure your MySQL database schema is up to date. From the project root, run:
   ```bash
   dotnet ef database update --project src/CIS.Infrastructure --startup-project src/CIS.API
   ```

3. Create a `.env` file in this directory (you can copy `.env.example`) with your database credentials.

## Usage

### Option 1: Automatic (Recommended)
Run the population script from this directory. It will handle both databases automatically:
```bash
python populate.py
```

### Option 2: Manual (Using exported scripts)
If you prefer to load the data manually, the script generates these files after its first execution:

- **MySQL**: `seed_mysql.sql`
- **MongoDB**: `seed_mongo.js`

#### Manual load via Docker
1. **Copy the scripts**: `docker cp seed_mysql.sql <container_name>:/seed_mysql.sql`
2. **Execute**: `docker exec -i <container_name> mysql -u root -psd5 sd3 < seed_mysql.sql`

## Utility Scripts

- **`clean_db.py`** (located at the project root): A safety utility to completely reset the MySQL database. Use this if you encounter "Table already exists" errors during migrations. It drops and recreates the database specified in your `.env`.

## Troubleshooting

- **"Unknown column 'Title'"**: Your MySQL schema is outdated. Run the `dotnet ef database update` command mentioned above.
- **"Table 'users' already exists"**: EF is trying to create tables that are already there but untracked. 
    1. Run `python clean_db.py` from the root to reset the DB.
    2. Run the `dotnet ef database update` command again.
- **MongoDB connection**: Verify the port in your `.env` matches the one in `docker-compose.yml` (default: 27018).

---

## ETL Migration Script (`etl_migrate.py`)

Used to migrate existing data from MySQL to MongoDB during maintenance windows.

1.  **Requirement**: Ensure both databases are running.
2.  **Run**:
    ```bash
    python etl_migrate.py
    ```
The script will clear the target MongoDB collections and perform a bulk load of all MySQL records, followed by a validation report to ensure zero data loss.

> [!NOTE]
> **Password Handling**: user passwords are stored with BCrypt, matching Spring Security's `PasswordEncoder`. The generated `seed_mysql.sql` and `seed_mongo.js` include a comment before each user insert with the plain login payload that can be used against `POST /api/v1/auth/login`.
