# Deployment Guide

## Prerequisites

- .NET 10 runtime or SDK
- SQL Server 2019+ or SQL Server 2022
- IIS, Windows Service, container host, or Kestrel behind a reverse proxy
- A valid RSA private key PEM for signing license files
- Restored `LicensingPortal` database from the supplied `.bak` file, or a database created by EF Core migrations

## Configuration Model

Do not store production secrets in `.env`, `appsettings.json`, or source control. Use:

- Local development: .NET User Secrets
- Server deployment: environment variables, platform secret settings, Windows service environment, IIS configuration, or CI/CD secret store
- Private key storage: server secret store only

The application reads these configuration keys:

| Key | Secret | Purpose |
|-----|--------|---------|
| `ConnectionStrings:DefaultConnection` | yes | SQL Server connection string |
| `Licensing:PrivateKeyPem` | yes | RSA private key used to sign device-bound license files |
| `AdminSeed:Enabled` | no | Enables/disables startup admin bootstrap; defaults to `false` |
| `AdminSeed:Email` | yes-ish | Initial admin e-mail address |
| `AdminSeed:Password` | yes | Initial admin password |
| `AdminSeed:FirstName` | no | Initial admin first name |
| `AdminSeed:LastName` | no | Initial admin last name |

## Local Secret Setup

From the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Initial Catalog=LicensingPortal;User ID=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Connection Timeout=30;" --project src/LicensingPortal.Web
dotnet user-secrets set "Licensing:PrivateKeyPem" "<private-key-pem>" --project src/LicensingPortal.Web
dotnet user-secrets set "AdminSeed:Enabled" "true" --project src/LicensingPortal.Web
dotnet user-secrets set "AdminSeed:Email" "admin@consolesoft.com" --project src/LicensingPortal.Web
dotnet user-secrets set "AdminSeed:Password" "<strong-admin-password>" --project src/LicensingPortal.Web
```

After the first admin is created, disable bootstrap:

```bash
dotnet user-secrets set "AdminSeed:Enabled" "false" --project src/LicensingPortal.Web
```

For server/CI environments, use double underscores:

```bash
ConnectionStrings__DefaultConnection="Server=<server>,1433;Initial Catalog=LicensingPortal;User ID=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Connection Timeout=30;"
Licensing__PrivateKeyPem="-----BEGIN PRIVATE KEY-----..."
AdminSeed__Enabled="true"
AdminSeed__Email="admin@consolesoft.com"
AdminSeed__Password="<strong-admin-password>"
```

## Database Setup With .bak

The preferred handoff model is a SQL Server `.bak` restore.

1. Restore the supplied `.bak` file on the target SQL Server.
2. Use `LicensingPortal` as the database name.
3. Create or assign a SQL login/user for the application.
4. Give the application user the required permissions for normal runtime access.
5. Configure `ConnectionStrings__DefaultConnection` as a server secret/app setting.

See [SQL Server .bak Teslim Notu](sql-server-bak-handoff.md) for the current backup file and restore example.

## Database Setup With EF Migrations

If no `.bak` is used, apply Entity Framework Core migrations:

```bash
dotnet tool restore
dotnet ef database update \
  --project src/LicensingPortal.Infrastructure \
  --startup-project src/LicensingPortal.Web
```

The migration chain creates Identity tables, core licensing tables, and default GlassSoft product data. Demo product seed data is removed by the latest migration.

## Admin User Seeding

`AdminUserInitializer` runs on startup:

- Ensures standard roles exist: `Admin`, `Operator`, `Support`, `Auditor`.
- If `AdminSeed:Enabled=true`, creates or updates the configured admin user.
- Adds the user to the configured admin role.

The initializer does not generate or log random passwords. If `AdminSeed:Email` or `AdminSeed:Password` is missing, it skips admin user seeding and logs a warning.

For production:

1. Start once with `AdminSeed__Enabled=true`, `AdminSeed__Email`, and `AdminSeed__Password`.
2. Log in and confirm the admin works.
3. Change `AdminSeed__Enabled=false`.
4. Restart the application.

## GlassSoft Client Settings

Each GlassSoft installation needs:

```json
{
  "License": {
    "ServerUrl": "https://licenses.consolesoft.com",
    "ApiKey": "lp_abcdefghijklmnopqrstuvwxyz012345"
  }
}
```

The API key is generated from **Admin > API Keys** or with the CLI. The client sends it as:

```http
Authorization: ApiKey <key>
```

## Updating

1. Deploy the new binaries.
2. Run `dotnet ef database update` if the release contains new migrations.
3. Restart the application host.
4. Confirm `/api/v1/licenses/activate` returns `401` without an API key and works with a valid API key.

## Troubleshooting

- `401 Unauthorized`: verify the API key is active, not expired, and sent as `Authorization: ApiKey <key>`.
- Activation returns `Lisans sunucusu yapılandırma hatası`: configure `Licensing:PrivateKeyPem`.
- SQL Server connection failures: verify server address, port, firewall rules, SQL login, TLS encryption, and `TrustServerCertificate` setting.
- Rate-limit errors (`429`): clients should retry with backoff; the public API limit is 20 requests/minute per IP.
