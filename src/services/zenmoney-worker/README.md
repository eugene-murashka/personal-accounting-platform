## ZenMoney Worker

Background worker service for syncing data from the ZenMoney API.

The service authenticates with a personal API token (Bearer token), sends periodic requests to `POST /v8/diff/`, and logs sync progress.

## Features

- Typed `HttpClient` for ZenMoney API integration
- Bearer token authentication from secure configuration sources
- Scheduled polling using `BackgroundService` + `PeriodicTimer`
- Environment-based configuration (`appsettings`, user secrets, CI/CD secrets)

## Project Structure

- `ZenMoney.Worker/Program.cs` - DI container and `HttpClient` setup
- `ZenMoney.Worker/Worker.cs` - scheduled execution loop
- `ZenMoney.Worker/ZenMoney/ZenMoneyClient.cs` - API client implementation
- `ZenMoney.Worker/ZenMoney/Contracts.cs` - request/response DTOs
- `ZenMoney.Worker/ZenMoney/ZenMoneySettings.cs` - strongly typed settings

## Configuration

### `appsettings.json`

```json
{
  "ZenMoney": {
    "BaseUrl": "https://api.zenmoney.ru/",
    "IntervalMinutes": 5
  }
}
```

### Required secret

The token must be provided via a secure source:

- key: `ZenMoney:Token`
- value: your ZenMoney Bearer token

## Local Development

### 1. Set user secret

```bash
dotnet user-secrets set "ZenMoney:Token" "your-token" --project .\src\services\zenmoney-worker\ZenMoney.Worker
```

### 2. Verify secrets

```bash
dotnet user-secrets list --project .\src\services\zenmoney-worker\ZenMoney.Worker
```

### 3. Run service

```bash
dotnet run --project .\src\services\zenmoney-worker\ZenMoney.Worker
```

## Production and CI/CD

Do not store tokens in repository files.

Use one of the following secret providers:

- GitHub Actions Secrets (for CI pipelines)
- Cloud secret managers (Azure Key Vault, AWS Secrets Manager, etc.)
- Secure host-level environment variables

The application reads configuration from the standard .NET configuration pipeline, so `ZenMoney:Token` can come from any secure provider.

## API Request Example

The worker sends requests in this format:

```http
POST https://api.zenmoney.ru/v8/diff/
Content-Type: application/json
Authorization: Bearer <token>

{
  "currentClientTimestamp": 0,
  "serverTimestamp": 0
}
```

## Build and Validation

```bash
dotnet build .\src\services\zenmoney-worker\ZenMoney.Worker\ZenMoney.Worker.csproj
```

## Troubleshooting

- `401 Unauthorized`: check `ZenMoney:Token` value and token validity.
- No periodic calls: check `ZenMoney:IntervalMinutes` and application logs.
- Base URL issues: ensure `ZenMoney:BaseUrl` is `https://api.zenmoney.ru/`.

## Notes

- Current implementation starts from `currentClientTimestamp = 0` and `serverTimestamp = 0`.
- For production-grade sync, persist `serverTimestamp` between restarts (file/database).
