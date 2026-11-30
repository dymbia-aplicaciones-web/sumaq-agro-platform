# SumaqAgro Platform

![Release](https://img.shields.io/badge/Release-v2.0.0-blue?style=flat&logo=github&logoColor=white)
![C# 14](https://img.shields.io/badge/C%23-14-239120?style=flat&logo=dotnet&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=flat&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-8.4-4479A1?style=flat&logo=mysql&logoColor=white)
![Scalar](https://img.shields.io/badge/Scalar-OpenAPI-1A1A1A?style=flat)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat)](LICENSE.md)

**Precision agriculture, farm management and digital quality certification for Peruvian producers.**

SumaqAgro is an agricultural management platform developed by **Dymbia** for farmers, cooperatives and agronomists, with a focus on Andean potato cultivation and specialty coffee production. It brings together plot management, campaign finances, satellite monitoring and harvest certification.

This repository contains the **C# / ASP.NET Core REST API**. The Vue / PrimeVue web application is maintained separately.

## Academic information

| Field | Details |
| --- | --- |
| University | Universidad Peruana de Ciencias Aplicadas (UPC) |
| Course | 1ASI0730 — Aplicaciones Web |
| Section | NRC 8130 |
| Academic term | 2026-20 |
| Instructor | Óscar Iván Villafuerte Bazán |
| Team | Dymbia |

## Capabilities

- Account registration, JWT authentication and password recovery.
- Producer and agronomist profiles, cooperatives, member invitations and assignments.
- Subscription plans, Mercado Pago checkout and optional local demo payments.
- Agricultural plots, geographic polygons, soil information, crop campaigns and cost ledgers.
- Pest reports, field inspections, technical prescriptions, satellite observations, weather forecasts and agroclimatic alerts.
- Harvest batches, quality certificates, PDF generation, QR codes and public certificate verification.
- English and Spanish localization for API messages.

## Technology stack

Versions below reflect the repository configuration.

| Area | Technology | Purpose |
| --- | --- | --- |
| Language and runtime | C# 14 / .NET 10 | Backend implementation |
| HTTP API | ASP.NET Core Web API | Controllers, routing and middleware |
| Persistence | EF Core 10 / MySql.EntityFrameworkCore 10 | MySQL access and database migrations |
| Local container database | MySQL 8.4 | Database image configured in Compose |
| API documentation | OpenAPI / Scalar.AspNetCore | API contract and interactive reference |
| Authentication | JWT / BCrypt.Net-Next | Bearer tokens and password hashing |
| Application messaging | Cortex.Mediator | Commands, events and pipeline behaviors |
| Documents | PDFsharp / QRCoder | Certificate PDFs and QR codes |
| Integrations | AgroMonitoring / Mercado Pago / Brevo | Agricultural data, payments and email |
| Packaging | Docker / Docker Compose | API image and local application stack |

## Architecture and organization

The API is organized as a modular application with six domain bounded contexts and a **Shared** kernel. Each context separates `Domain`, `Application`, `Infrastructure` and `Interfaces`; localized resources are kept in `Resources`. Domain-driven design patterns include repositories, command/query services and context facades for cross-context collaboration.

| Bounded context | Responsibilities | Documentation |
| --- | --- | --- |
| IAM | Accounts, authentication and password recovery | [IAM](docs/bounded-contexts/iam.md) |
| Profiles | Profiles, cooperatives, memberships and agronomist assignments | [Profiles](docs/bounded-contexts/profiles.md) |
| Subscriptions | Plans, subscriptions and payments | [Subscriptions](docs/bounded-contexts/subscriptions.md) |
| Farming | Plots, polygons, campaigns and financial ledgers | [Farming](docs/bounded-contexts/farming.md) |
| Crop | Inspections, prescriptions, monitoring and alerts | [Crop](docs/bounded-contexts/crop.md) |
| Certification | Harvest batches, certificates and verification | [Certification](docs/bounded-contexts/certification.md) |

| Path | Contents |
| --- | --- |
| `SumaqAgro.Platform/` | API project, bounded contexts, Shared and application startup |
| `SumaqAgro.Platform/Migrations/` | EF Core schema migrations |
| `SumaqAgro.Platform/Requests/` | Manual HTTP examples for Rider |
| `tests/SharedIam.Verification/` | Executable verification project |
| `docs/bounded-contexts/` | Domain documentation |
| `docs/class-diagrams/` | Class diagram documentation |
| `Dockerfile` / `compose.yaml` | Container image and local stack |

## Run locally

### Prerequisites

- .NET 10 SDK compatible with the project and `global.json`.
- A running MySQL instance; Compose uses MySQL 8.4.
- A dedicated local database and a user with schema permissions for migrations.
- Provider credentials for the external features you intend to exercise.

Run the following commands from the repository root using PowerShell.

### 1. Configure local secrets

Replace the connection placeholders with your local values:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=sumaq_agro_integration;User ID=YOUR_MYSQL_USER;Password=YOUR_MYSQL_PASSWORD;" --project .\SumaqAgro.Platform

# Generate once and retain the key between restarts.
$jwtBytes = New-Object byte[] 64
$jwtGenerator = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$jwtGenerator.GetBytes($jwtBytes)
$jwtGenerator.Dispose()
$jwtKeyBase64 = [Convert]::ToBase64String($jwtBytes)
dotnet user-secrets set "TokenSettings:Secret" $jwtKeyBase64 --project .\SumaqAgro.Platform
```

The JWT signing key must be Base64-encoded and contain at least 32 random bytes after decoding. Token expiration defaults to 30 minutes. Replacing the signing key invalidates existing tokens.

### 2. Build and start the API

```powershell
dotnet restore .\SumaqAgro.Platform.sln
dotnet build .\SumaqAgro.Platform.sln --no-restore

$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project .\SumaqAgro.Platform --no-launch-profile -- --urls http://localhost:5192
```

`--no-launch-profile` prevents the repository's launch profile from overriding the local database and token settings configured above. Environment variables already defined in your shell also take precedence over User Secrets; check them if unexpected configuration is used.

**Development applies pending EF Core migrations at startup.** Confirm that the connection targets your dedicated local database before starting.

### 3. Explore the API

| Resource | Local URL |
| --- | --- |
| API base | `http://localhost:5192/api/v1` |
| Scalar reference | [http://localhost:5192/scalar/v1](http://localhost:5192/scalar/v1) |
| OpenAPI document | [http://localhost:5192/openapi/v1.json](http://localhost:5192/openapi/v1.json) |

Register through `POST /api/v1/users`, authenticate through `POST /api/v1/tokens`, and use the returned token in Scalar's Bearer authentication settings. Role, ownership and subscription rules apply to subsequent requests.

Scalar and the OpenAPI document are mapped only in **Development**.

## Configuration and integrations

Use User Secrets for local development and environment variables for deployment. ASP.NET Core maps double underscores in environment variable names to configuration section separators.

| Configuration key | Environment variable | Purpose |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | MySQL connection |
| `TokenSettings:Secret` | `TokenSettings__Secret` | Base64 JWT signing key |
| `Cors:AllowedOrigins:0` | `Cors__AllowedOrigins__0` | First allowed frontend origin; add indexed entries as needed |
| `AgroMonitoring:ApiKey` | `AgroMonitoring__ApiKey` | Satellite and weather integration |
| `Payments:MercadoPago:AccessToken` | `Payments__MercadoPago__AccessToken` | Payment provider access |
| `Certification:PublicBaseUrl` | `Certification__PublicBaseUrl` | Public base URL used by certificates |
| `Database:ApplyMigrations` | `Database__ApplyMigrations` | Opt-in startup migrations outside Development |
| `Subscriptions:DemoPayments:Enabled` | `Subscriptions__DemoPayments__Enabled` | Local simulated payments; disabled by default |

Email configuration is split between `Iam:PasswordRecovery` and `Notifications:Email`, with Brevo provider settings under their respective `Brevo` sections. See `appsettings.json` and the configuration mapping in `Program.cs` for supported settings and compatibility aliases. Configure frontend recovery URLs and payment callbacks for the target environment.

Set explicit allowed origins for deployment; the current CORS policy permits any origin when the list is empty. Keep credentials, provider tokens and private HTTP client environments out of version control.

## Local payment workflow

An individual farmer needs an active **SEED** subscription before registering a plot. A `422 PlotPlanRequired` response indicates that this business prerequisite has not been met.

For local testing, enable simulated payments and restart the API:

```powershell
dotnet user-secrets set "Subscriptions:DemoPayments:Enabled" "true" --project .\SumaqAgro.Platform
```

Then send an authenticated `POST /api/v1/subscriptions/me/demo-payments` request:

```json
{
  "planCode": "SEED",
  "billingCycle": "MONTHLY",
  "simulatedOutcome": "COMPLETED"
}
```

Demo payments do not contact Mercado Pago. Keep them disabled in deployed environments. The provider-backed workflow uses `checkout-sessions` and `payment-confirmations` under `/api/v1/subscriptions/me`.

## Verification and HTTP examples

The verification project is an executable application rather than a conventional test-runner project. Run it with:

```powershell
dotnet run --project .\tests\SharedIam.Verification
```

For manual API workflows, use the [Requests guide](SumaqAgro.Platform/Requests/README.md). It explains account roles, subscription requirements, execution order and provider prerequisites. Use actual resource IDs returned by earlier requests and a dedicated test database. These examples are not automated end-to-end tests.

## Docker and deployment

The multi-stage Dockerfile builds and publishes the API with the .NET 10 SDK, then runs it on the ASP.NET Core 10 runtime as the image's application user. It installs DejaVu fonts for certificate PDF generation. The API listens on `PORT` when provided, or port `8080` by default.

Build the backend image from the repository root:

```powershell
docker build -t sumaqagro-platform:local .
```

The current `compose.yaml` starts MySQL, the API and a separate frontend. Before running `docker compose up --build`:

1. Set `SUMAQAGRO_DB_PASSWORD`, `SUMAQAGRO_DB_ROOT_PASSWORD` and `SUMAQAGRO_JWT_KEY` in your local environment. The JWT key must be Base64-encoded.
2. Update `frontend.build` to your frontend checkout. Its current value is `../PROYECTO-WEB-FRONTEND`; the Compose file does not currently consume a `SUMAQAGRO_FRONTEND_PATH` variable.
3. Review the public URL and frontend proxy configuration. Compose publishes the frontend at `http://localhost:8080`; the backend has no direct host port mapping.

Compose runs the backend in **Production**, enables startup migrations and leaves demo payments disabled unless `SUMAQAGRO_DEMO_PAYMENTS_ENABLED` is set. Scalar is therefore unavailable in this stack by default.

Outside Development, migrations run at startup only when `Database__ApplyMigrations=true`. Review schema changes and backups before enabling this against a deployed database. Local source changes do not update a remote deployment automatically.

## Project resources

- [Bounded context documentation](docs/bounded-contexts/)
- [Class diagrams](docs/class-diagrams/)
- [Manual API requests](SumaqAgro.Platform/Requests/README.md)
- [Final project report](https://github.com/dymbia-aplicaciones-web/sumaq-agro-report)
- [Landing page repository](https://github.com/dymbia-aplicaciones-web/sumaq-agro-website)
- [Contribution guidelines](CONTRIBUTING.md)
- [Changelog](CHANGELOG.md)

## License

Distributed under the [MIT License](LICENSE.md).
