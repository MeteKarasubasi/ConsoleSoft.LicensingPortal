# Solution Architecture

ConsoleSoft.LicensingPortal is a .NET 10 ASP.NET Core MVC/Razor Pages application that manages product licenses, customers, installations, and API keys for GlassSoft.

## Project Structure

| Project | Responsibility |
|---------|----------------|
| `LicensingPortal.Domain` | Entities, enums, and domain interfaces. No external dependencies. |
| `LicensingPortal.Application` | Use cases, DTOs, and service interfaces (e.g., license activation). Depends on Domain. |
| `LicensingPortal.Infrastructure` | Data access (`ApplicationDbContext`, repositories, migrations), Identity, licensing services (RSA signing), e-mail, audit, and webhook dispatch. Depends on Application and Domain. |
| `LicensingPortal.Web` | ASP.NET Core MVC/Razor Pages UI, public API controllers, middleware, and hosted services. Depends on Application and Infrastructure. |
| `LicensingPortal.Cli` | Administrative command-line tool for generating licenses, API keys, and admin users. |
| `tests/*` | Unit and integration tests. |

## Key Layers

### Domain

- Entities: `Product`, `LicensePolicy`, `Feature`, `Customer`, `Installation`, `License`, `Machine`, `ApiKey`, `WebhookSubscription`, etc.
- Interfaces: `ILicenseGeneratorService`, `ILicenseValidatorService`, `IMachineFingerprintService`, `IRepository<T>`, `IUnitOfWork`.

### Application

- `ILicenseActivationService` / `LicenseActivationService`: validates license/machine constraints and produces signed license files.
- `IWebhookDispatcher`: dispatches domain events to subscribed HTTPS endpoints.
- DTOs: `LicenseActivationRequest`, `LicenseActivationResponse`, `LicenseValidationRequest`, `LicenseValidationResponse`.

### Infrastructure

- `ApplicationDbContext`: Entity Framework Core context backed by SQL Server, using ASP.NET Core Identity for `PortalUser`.
- Repository / Unit of Work: generic data access wrappers.
- `LicenseGeneratorService`: RSA-3072 signing of license payloads.
- `ApiKeyAuthenticationMiddleware`: authenticates API requests by validating key hashes.
- `WebhookDispatcher`: fires JSON webhooks with HMAC-SHA256 signatures.

### Web

- **Admin area** (`/Admin`): Dashboard, customers, installations, licenses, products, policies, features, machines, reports, audit logs, API keys, and roles.
- **Portal area** (`/Portal`): Customer self-service login and license views.
- **Public API** (`/api/v1`): License activation and validation endpoints.
- Middleware: API-key authentication, rate limiting, authentication/authorization.
- Hosted services: secret-backed admin user bootstrap, license-expiration notifications.

## Data Flow

1. An admin creates a customer, installation, license policy, and license in the admin portal.
2. GlassSoft client calls `POST /api/v1/licenses/activate` with the license key, installation ID, and machine fingerprint.
3. `ApiKeyAuthenticationMiddleware` validates the API key.
4. `LicenseActivationService` verifies the license and machine limits, generates an RSA-signed license file, and saves the machine record.
5. On success, a `license.activated` webhook is dispatched to all active subscriptions.
6. GlassSoft stores the signed license file and validates it locally with the product public key.

## Security

- ASP.NET Core Identity for admin users with roles.
- API-key authentication for public API access.
- Rate limiting (`PublicApi` for API, `Admin` for admin area).
- RSA-signed license files prevent tampering.
- Soft deletes via global query filters on `BaseEntity`.
- Production secrets are supplied through User Secrets, server/app secret settings, or CI/CD secret stores; they are not stored in `.env` or committed appsettings files.
