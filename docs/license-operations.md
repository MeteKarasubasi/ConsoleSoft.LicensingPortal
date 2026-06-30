# License Operations

## Recommended Workflow

The safest license flow is:

1. Create or select the product.
2. Create the customer.
3. Create the customer installation.
4. Create the license from the admin panel.
5. Send only the `LicenseKey` and `InstallationId` to the customer.
6. GlassSoft activates online once and receives a signed, machine-bound `license.json`.
7. GlassSoft validates the signed file offline after activation.

Do not pre-generate and e-mail `license.json` files. The license file must be produced during activation because it contains the machine fingerprint.

## Single License Creation

Use the admin panel for normal sales:

- `/Admin/Customers` creates the customer.
- `/Admin/Installations` creates the product installation and `InstallationId`.
- `/Admin/Licenses/CreateStep1` and `CreateStep2` create the license.
- `/Admin/ApiKeys` creates the API key used by GlassSoft.

This is the most auditable path because it records the customer, installation, license limits, modules, expiration and later device activations in one place.

## Bulk License Creation

Use the CLI when many licenses must be generated for existing product/customer/installation records:

```bash
dotnet run --project tools/LicensingPortal.Cli -- generate-licenses \
  --product-id 1 \
  --customer-id 10 \
  --installation-id 25 \
  --policy-id 1 \
  --count 5 \
  --max-users 20 \
  --max-machines 7 \
  --modules Customers,Sales,Inventory,Reports
```

The CLI expects the database to be configured through secrets or environment variables. For CI-style usage, prefer environment variables with double underscores:

```bash
ConnectionStrings__DefaultConnection="Server=<server>,1433;Initial Catalog=LicensingPortal;User ID=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Connection Timeout=30;"
Licensing__PrivateKeyPem="-----BEGIN PRIVATE KEY-----..."
```

## RSA Key Pair

Generate a signing key pair once per signing identity:

```bash
dotnet run --project tools/LicensingPortal.Cli -- generate-key-pair
```

Store:

- Private key: `Licensing:PrivateKeyPem` secret on the licensing server.
- Public key: product metadata and GlassSoft offline validator configuration.

Rotating keys should be treated as a release event because existing offline license files are validated with the public key known by the client.

## Activation Test

After creating a license and API key, test activation:

```bash
curl -X POST "https://licenses.consolesoft.com/api/v1/licenses/activate" \
  -H "Authorization: ApiKey <api-key>" \
  -H "Content-Type: application/json" \
  -d '{
    "licenseKey": "<license-key>",
    "installationId": "<installation-id>",
    "machineFingerprint": "test-fingerprint-001",
    "machineName": "TEST-PC",
    "osInfo": "Windows 11"
  }'
```

Expected result:

- `200 OK`
- `isValid: true`
- non-empty `licenseFile`
- a new active machine under the license

Then test the machine limit by activating unique fingerprints until `MaxMachines` is reached. The next unique fingerprint should return `400 Bad Request` with a device-limit message.

## Best Operating Model

- Admin panel is the source of truth for normal sales and support operations.
- CLI is for batch/internal automation only.
- `license.json` is generated only by the activation endpoint.
- Device removal should be done from admin panel or customer portal, not by deleting database rows manually.
- Secrets live in User Secrets, server/app secret settings or CI/CD secret stores.
