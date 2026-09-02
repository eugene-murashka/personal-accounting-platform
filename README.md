# Personal Accounting Platform

Open-source personal finance platform with Zenmoney synchronization, custom expense analytics, and CI/CD-first development.

> Status: MVP in progress — Spendmap is deployable via Docker Compose; backend storage is next.

## Goals

- Sync transactions from Zenmoney API
- Keep transaction data up to date on schedule
- Build custom analytics dashboards
- Practice production-style architecture and delivery

## MVP Scope

- Zenmoney ingest worker (scheduled diff sync)
- PostgreSQL storage with upsert/reconciliation
- REST API for querying and metadata updates
- Angular frontend (Spendmap) for dashboard and filtering
- Automated unit and integration tests in CI (planned)

## Repository layout

```text
personal-accounting-platform/
  docker-compose.yml          # Spendmap + optional Postgres
  .env.example                # copy to .env on the server (not committed)
  src/
    frontend/spendmap/        # Angular app
    services/
      zenmoney-worker/        # background sync from Zenmoney API
      Transactions.Api/       # ASP.NET Web API (scaffold)
```

## Architecture (high level)

- `zenmoney-worker`: fetches incremental diffs from Zenmoney API on a timer
- `storage` (in progress): persists and upserts entities in PostgreSQL
- `Transactions.Api`: serves data to the UI and accepts metadata updates
- `spendmap`: Angular SPA
- `pdf-ai-service` (planned): extracts transactions from PDF via LLM API

## Tech Stack

- ASP.NET (.NET 10)
- Entity Framework Core + PostgreSQL (planned for storage layer)
- Angular 22 (Spendmap)
- Docker / Docker Compose
- GitHub Actions (planned)

RabbitMQ may be added later for event-driven ingestion; the current MVP path is worker → PostgreSQL.

## Deployment (VPS)

Manual deploy first: `git pull` on the server, then Docker Compose.

1. Clone to `/opt/apps/personal-accounting-platform` (or another fixed path).
2. Copy secrets: `cp .env.example .env` and set at least `POSTGRES_PASSWORD` if using the database profile.
3. Start the frontend:

   ```bash
   docker compose up -d --build
   ```

4. Optionally start PostgreSQL (not exposed publicly):

   ```bash
   docker compose --profile data up -d
   ```

Spendmap listens on `${SPENDMAP_PORT:-80}`. Ensure the host firewall allows HTTP (e.g. UFW `80/tcp`).

Update after a push:

```bash
git pull
docker compose up -d --build
```

## Roadmap

- [x] Stage 0: monorepo layout, Dockerfiles, Compose for Spendmap
- [ ] Stage 1: PostgreSQL model + EF Core + persist sync state and entities
- [ ] Stage 2: Zenmoney worker writes to DB (idempotent upsert)
- [ ] Stage 3: Transactions API + Spendmap dashboard wired to real data
- [ ] Stage 4: PDF/AI extraction and reconciliation
- [ ] Stage 5: CI/CD (GitHub Actions), HTTPS reverse proxy, hardening

## Contributing

Issues and pull requests are welcome. Please open an issue first for major changes.

## License

MIT

## Disclaimer

This project is an independent open-source initiative and is not affiliated with, endorsed by, or sponsored by Zenmoney.
