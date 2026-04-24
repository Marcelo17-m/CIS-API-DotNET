# Database Setup — CIS Project

This folder contains the MongoDB initialization script and configuration
for running the database layer via Docker Compose.

---

## Prerequisites

- [Docker](https://www.docker.com/) and Docker Compose installed
- A `.env` file at the root of the project (see below)

---

## Environment Variables

Copy the provided example file and fill in your values:

```bash
cp .env.example .env
```

| Variable              | Description                              |
|-----------------------|------------------------------------------|
| `MONGO_ROOT_USER`     | Root admin username for MongoDB          |
| `MONGO_ROOT_PASSWORD` | Root admin password for MongoDB          |
| `MONGO_DATABASE`      | Name of the database to initialize       |
| `MONGO_PORT`          | Host port mapped to MongoDB (default: `27017`) |

> **Never commit the `.env` file.** It is already listed in `.gitignore`.

---

## Initialization Process

When the MongoDB container starts for the first time, it automatically
executes `mongo-init/init.js`. This script:

1. Switches to the `cis_db` database.
2. Creates a dedicated application user (`cis_user`) with `readWrite`
   permissions, scoped only to `cis_db`. This avoids using the root
   account from within the application.
3. Creates the initial collections: `users`, `topics`, `ideas`, `votes`.

The script runs **only once** — on the first container startup when the
data volume is empty. Subsequent restarts will not re-run it.

---

## Starting the Services

```bash
# From the project root
docker compose up -d
```

This starts two services:

- **mongodb** — the database engine, exposed on `MONGO_PORT`.
- **mongo-express** — a web-based database management tool, available
  at `http://localhost:8081`. It will only start once MongoDB passes
  its health check.

## Stopping the Services

```bash
docker compose down          # stops containers, keeps data volume
docker compose down -v       # stops containers AND removes data volume
```

---

## Connection String (local development)