# Personal Accounting Platform

Open-source personal finance platform with Zenmoney synchronization, custom expense analytics, and CI/CD-first development.

> Status: MVP in progress

## Goals

- Sync transactions from Zenmoney API
- Keep transaction data up to date on schedule
- Build custom analytics dashboards
- Practice production-style architecture and delivery

## MVP Scope

- Zenmoney ingest service
- MongoDB-based storage and reconciliation
- REST API for querying and updates
- Angular frontend for dashboard and filtering
- Automated unit and integration tests in CI

## Architecture (high level)

- `ingest-service`: fetches data from Zenmoney API
- `storage-service`: persists and updates transaction data in MongoDB
- `api-service`: serves data to UI and accepts metadata updates
- `frontend`: Angular application
- `pdf-ai-service` (planned): extracts transactions from PDF via LLM API

## Tech Stack

- ASP.NET Web API
- Angular
- MongoDB
- RabbitMQ (planned)
- Docker / Docker Compose
- GitHub Actions

## Roadmap

- [ ] Stage 0: repository setup, CI skeleton, project docs
- [ ] Stage 1: storage service + MongoDB model
- [ ] Stage 2: Zenmoney ingest + scheduled sync
- [ ] Stage 3: API + Angular dashboard
- [ ] Stage 4: PDF/AI extraction and reconciliation
- [ ] Stage 5: hardening (security, monitoring, performance)

## Contributing

Issues and pull requests are welcome. Please open an issue first for major changes.

## License

MIT

## Disclaimer

This project is an independent open-source initiative and is not affiliated with, endorsed by, or sponsored by Zenmoney.
