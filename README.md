# SumaqAgro Platform

SumaqAgro is an agricultural management platform developed by **Dymbia** for Peruvian farmers, cooperatives and agronomists. This repository contains its C# REST API for Andean potato and specialty coffee production, adapted from the [Java implementation](https://github.com/dymbia-opensource/sumaq-agro-platform). The Vue/PrimeVue frontend lives in a separate repository.

| Academic information | Details |
| --- | --- |
| University | Universidad Peruana de Ciencias Aplicadas (UPC) |
| Course | 1ASI0730 Aplicaciones Web |
| Section | NRC 8130 |
| Academic term | 2026-20 |
| Instructor | Óscar Iván Villafuerte Bazán |
| Team | Dymbia |

## Backend

ASP.NET Core on **.NET 10**, EF Core with MySQL, JWT bearer authentication, Cortex.Mediator, OpenAPI and Scalar. Code is organized into six bounded contexts and a Shared kernel.

| Context | Responsibilities |
| --- | --- |
| [IAM](docs/bounded-contexts/iam.md) | Registration, authentication and password recovery |
| [Profiles](docs/bounded-contexts/profiles.md) | Profiles, cooperatives, members, invitations and assignments |
| [Subscriptions](docs/bounded-contexts/subscriptions.md) | Plans, subscriptions, Mercado Pago and optional demo payments |
| [Farming](docs/bounded-contexts/farming.md) | Plots, polygons, soil, campaigns and cost ledgers |
| [Crop](docs/bounded-contexts/crop.md) | Reports, inspections, prescriptions, satellite observations, weather and alerts |
| [Certification](docs/bounded-contexts/certification.md) | Harvest processing, quality, certificates, PDF/QR and public verification |

## Run locally

Install the .NET 10 SDK and start MySQL. Use a **separate local test database**, such as sumaq_agro_integration. It is independent of the deployed Railway database. From the repository root, replace the connection values locally:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=localhost;Port=3306;Database=sumaq_agro_integration;User ID=YOUR_MYSQL_USER;Password=YOUR_MYSQL_PASSWORD;' --project .\SumaqAgro.Platform

# Compatible with Windows PowerShell and PowerShell 7.
$jwtBytes = New-Object byte[] 64
$jwtGenerator = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$jwtGenerator.GetBytes($jwtBytes)
$jwtGenerator.Dispose()
$jwtKeyBase64 = [Convert]::ToBase64String($jwtBytes)
dotnet user-secrets set "TokenSettings:Secret" $jwtKeyBase64 --project .\SumaqAgro.Platform

dotnet restore
dotnet build
dotnet run --project .\SumaqAgro.Platform --launch-profile SumaqAgro.Platform
```

The JWT secret must encode at least 32 random bytes in Base64. Token expiration defaults to 30 minutes. Do not regenerate the key on every start: that invalidates existing tokens. Credentials belong in User Secrets or deployment environment variables, not Git.

The launch profile uses Development and port **5192**. **Development automatically applies pending migrations at startup**; the MySQL user needs schema permissions. Verify the connection before starting. Do not point this workflow at the deployed database without reviewing its schema, migrations and backup.

## Try the API

1. Open [Scalar](http://localhost:5192/scalar/v1).
2. Register through POST /api/v1/users, then authenticate through POST /api/v1/tokens.
3. Paste the returned token into Scalar's Bearer authentication. Role, ownership and subscription rules still apply.
4. A farmer needs an active SEED subscription to register an individual plot. The 422 PlotPlanRequired response is an expected business rule.

The [Requests folder](SumaqAgro.Platform/Requests/README.md) contains manual examples and prerequisites, not automatic end-to-end tests.

For **local testing only**, enable demo payments and restart the API:

```powershell
dotnet user-secrets set "Subscriptions:DemoPayments:Enabled" "true" --project .\SumaqAgro.Platform
```

POST /api/v1/subscriptions/me/demo-payments with:

```json
{"planCode":"SEED","billingCycle":"MONTHLY","simulatedOutcome":"COMPLETED"}
```

Demo payments do not contact Mercado Pago and are disabled by default. Do not enable them in the deployed environment. The provider flow uses checkout-sessions and payment-confirmations under /api/v1/subscriptions/me.

## Frontend handoff

Start with the [integration guide](docs/integration/README.md), [Vue adapter changes](docs/integration/frontend-changes.md) and [exported OpenAPI](docs/integration/openapi.json). The inventory contains **78 operations in 63 routes**, excluding the optional demo operation. Existing Vue adapters still require the documented changes.

For a standalone API, configure the frontend's SUMAQAGRO_API_PROXY_TARGET as http://127.0.0.1:5192. Its current default target is the Docker gateway on port 8080.

## Verification

```powershell
dotnet run --project tests/SharedIam.Verification/SharedIam.Verification.csproj --no-restore --disable-build-servers -p:UseSharedCompilation=false
node docs/integration/check-contracts.cjs
```

The current suite has **315 accumulated checks** for domain rules, HTTP flows, access, events, providers and OpenAPI. It runs in process with simulated persistence/providers; it does not contact MySQL, SMTP or payment services. Real MySQL, frontend and provider sandbox integration remain separate acceptance steps. See [verification and contract regeneration](docs/integration/verification.md).

## External services and deployment

Core deployment keys are ConnectionStrings__DefaultConnection and TokenSettings__Secret. Additional services require AgroMonitoring:ApiKey, Payments:MercadoPago:AccessToken and the email settings described by appsettings. Configure provider callbacks and public URLs for the target environment as well.

The Dockerfile runs the API and includes fonts for certificate PDFs. The local compose.yaml stack requires SUMAQAGRO_DB_PASSWORD, SUMAQAGRO_DB_ROOT_PASSWORD, SUMAQAGRO_JWT_KEY (Base64) and SUMAQAGRO_FRONTEND_PATH pointing to a separate frontend checkout. It applies migrations; demo payments default to disabled.

Production applies migrations only when Database__ApplyMigrations=true. Scalar is exposed only in Development. Editing this repository alone does not update Railway or its database.

## Project links

- [Final project report](https://github.com/dymbia-aplicaciones-web/sumaq-agro-report)
- [Landing page repository](https://github.com/dymbia-aplicaciones-web/sumaq-agro-website)
- [Contribution guidelines](CONTRIBUTING.md)
- [Changelog](CHANGELOG.md)
- [MIT License](LICENSE.md)
