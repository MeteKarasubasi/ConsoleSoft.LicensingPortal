# Public API Contract

The public API is hosted under `/api/v1` and is protected by API-key authentication.

## Authentication

Every request must include the `Authorization` header:

```http
Authorization: ApiKey <api-key>
```

API keys are generated from the admin portal or the CLI. A key has the format `lp_<32-char-alphanumeric-secret>`. The server validates the key by its prefix and SHA-256 hash of the secret.

Missing, malformed, or invalid keys return `401 Unauthorized`.

## Rate Limiting

Public API endpoints are limited by the `PublicApi` policy: **20 requests per minute per IP address**. Exceeding the limit returns `429 Too Many Requests`.

---

## POST `/api/v1/licenses/activate`

Activates a license for a machine and returns a signed license file.

### Request

```http
POST /api/v1/licenses/activate HTTP/1.1
Authorization: ApiKey lp_...
Content-Type: application/json
```

```json
{
  "licenseKey": "GLASSOFT-2026-001-ABCD",
  "installationId": "a1b2c3d4e5f6...",
  "machineFingerprint": "fp-pc-001",
  "machineName": "PC-001",
  "osInfo": "Windows 11"
}
```

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| `licenseKey` | string | yes | License key issued by the portal. |
| `installationId` | string | yes | Customer installation identifier. |
| `machineFingerprint` | string | yes | Unique machine fingerprint. |
| `machineName` | string | no | Human-readable machine name. |
| `osInfo` | string | no | Operating system information. |

### Success Response (`200 OK`)

```json
{
  "isValid": true,
  "status": "Active",
  "licenseFile": "{\"payload\":\"...\",\"signature\":\"...\"}",
  "message": "Aktivasyon başarılı.",
  "expiresAtUtc": "2027-06-28T00:00:00Z",
  "maxUsers": 10,
  "maxMachines": 2,
  "modules": ["Customers", "Sales"]
}
```

### Error Response (`400 Bad Request`)

```json
{
  "isValid": false,
  "status": "Rejected",
  "licenseFile": null,
  "message": "Cihaz limiti dolu (2/2). Mevcut cihazlardan birini deaktive edin.",
  "expiresAtUtc": null,
  "maxUsers": null,
  "maxMachines": null,
  "modules": []
}
```

---

## POST `/api/v1/licenses/validate`

Validates whether a license is active and whether the machine is registered.

### Request

```http
POST /api/v1/licenses/validate HTTP/1.1
Authorization: ApiKey lp_...
Content-Type: application/json
```

```json
{
  "licenseKey": "GLASSOFT-2026-001-ABCD",
  "machineFingerprint": "fp-pc-001"
}
```

### Success Response (`200 OK`)

```json
{
  "isValid": true,
  "status": "Active",
  "message": "Lisans geçerli.",
  "expiresAtUtc": "2027-06-28T00:00:00Z",
  "maxUsers": 10,
  "maxMachines": 2,
  "modules": ["Customers", "Sales"]
}
```

### Error Response (`400 Bad Request`)

```json
{
  "isValid": false,
  "status": "Invalid",
  "message": "Bu cihaz lisans altında kayıtlı değil.",
  "expiresAtUtc": null,
  "maxUsers": null,
  "maxMachines": null,
  "modules": []
}
```

---

## Error Codes

| HTTP Status | Meaning |
|-------------|---------|
| `200 OK` | Request succeeded. The `isValid` field still indicates business-level success/failure. |
| `400 Bad Request` | The payload was processed but the license request was rejected (see response message). |
| `401 Unauthorized` | API key missing, malformed, expired, or invalid. |
| `429 Too Many Requests` | Public API rate limit exceeded. |
| `500 Internal Server Error` | Unexpected server error. |
