# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0]

This release consolidates the SumaqAgro backend built with C# 14 and
ASP.NET Core Web API on .NET 10. The Vue / PrimeVue frontend is maintained
in a separate repository.

### Added

- **IAM**
  - Account registration and JWT bearer authentication.
  - Password hashing with BCrypt.
  - Password recovery with Brevo email integration.

- **Profiles**
  - Producer and agronomist profile management.
  - Cooperative registration and membership management.
  - Member invitations and agronomist assignments.

- **Subscriptions**
  - Subscription plans and payment management.
  - Mercado Pago checkout integration.
  - Optional demo payments for local development.

- **Farming**
  - Agricultural plot and geographic polygon management.
  - Soil information and crop campaigns.
  - Campaign cost ledgers.
  - Subscription and ownership validation for plot operations.

- **Crop**
  - Pest reports, field inspections and technical prescriptions.
  - Satellite observations and weather forecasts.
  - Agroclimatic alerts and regional bulletins.
  - AgroMonitoring integration and background satellite imports.

- **Certification**
  - Harvest batch and quality certificate management.
  - Certificate PDF generation with PDFsharp.
  - QR code generation with QRCoder.
  - Public certificate verification and certificate revocation.

- **Shared Infrastructure**
  - Global exception handling and standardized problem responses.
  - English and Spanish localization.
  - Cortex.Mediator command pipelines and domain event handling.
  - Configurable CORS policy.

- **Development and Deployment**
  - Interactive API documentation with Scalar and OpenAPI.
  - Manual HTTP request examples for Rider.
  - Executable verification project.
  - Docker image and Docker Compose configuration.
  - Bounded context documentation and class diagrams.

### Changed

- Standardized the backend on **C# 14 and ASP.NET Core on .NET 10**.
- Organized the application into six bounded contexts:
  IAM, Profiles, Subscriptions, Farming, Crop and Certification.
- Implemented MySQL persistence with Entity Framework Core 10.
- Standardized configuration through `appsettings.json`,
  local User Secrets and environment variables.
- Configured automatic database migrations in Development and
  optional startup migrations in other environments.
- Restricted Scalar and OpenAPI endpoints to Development.
- Updated the README with backend badges, architecture,
  local setup, configuration and deployment instructions.