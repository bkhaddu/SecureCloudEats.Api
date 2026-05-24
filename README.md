# SecureCloudEats API

Backend API for SecureCloudEats food ordering, payment, and delivery tracking.

## Tech Stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core (SQL Server)
- JWT Authentication
- Razorpay integration (order creation + signature verification + webhook)
- Google Maps key passthrough for frontend config

## Features

- User registration and login
- Role-based access (`Customer`, `Admin`, `Driver`)
- Restaurant and food item management
- Cart/order flow with Razorpay payment
- Payment verification and webhook reconciliation
- Delivery tracking APIs
- Auth endpoint rate limiting

## Project Structure

- `Controllers/` API endpoints
- `Data/` EF DbContext and seed logic
- `DTOs/` request/response contracts
- `Models/` entity models
- `Services/` JWT and Razorpay services
- `Program.cs` app startup and middleware pipeline

## Prerequisites

- .NET SDK 10+
- SQL Server (local or remote)
- Razorpay test/live account
- Google Maps Browser API key (for frontend map/autocomplete)

## Configuration

Do not store secrets in `appsettings.json`.
Use User Secrets (local), environment variables, or Key Vault.

### Required secrets (local dev)

Run in this folder:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SecureCloudEatsDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Issuer" "SecureCloudEats"
dotnet user-secrets set "Jwt:Audience" "SecureCloudEatsUsers"
dotnet user-secrets set "Jwt:Key" "<your-strong-32-byte-or-longer-secret>"

dotnet user-secrets set "Razorpay:KeyId" "<your-razorpay-key-id>"
dotnet user-secrets set "Razorpay:KeySecret" "<your-razorpay-key-secret>"
dotnet user-secrets set "Razorpay:WebhookSecret" "<your-razorpay-webhook-secret>"

dotnet user-secrets set "GoogleMaps:BrowserKey" "<your-google-maps-browser-key>"

dotnet user-secrets set "BootstrapAdmin:Password" "<strong-admin-password>"
```

Notes:

- `Jwt:Key` must be at least 32 bytes.
- Do not wrap secret values with `< >` when actually setting them.
- `BootstrapAdmin:Password` is required for first admin seed.

## Run

```powershell
dotnet restore
dotnet run
```

Default local URLs are in `Properties/launchSettings.json`.

## Build

```powershell
dotnet build
```

If build fails with file lock errors, stop running API/Visual Studio process and retry.

## API Highlights

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/restaurants`
- `POST /api/restaurants` (Admin)
- `PUT /api/restaurants/{id}` (Admin)
- `DELETE /api/restaurants/{id}` (Admin, soft deactivate)
- `GET /api/fooditems/restaurant/{restaurantId}`
- `POST /api/fooditems` (Admin)
- `PUT /api/fooditems/{id}` (Admin)
- `DELETE /api/fooditems/{id}` (Admin, soft deactivate)
- `POST /api/orders/create`
- `POST /api/orders/verify-payment`
- `POST /api/orders/razorpay-webhook`
- `GET /api/orders/my-orders`
- `GET /api/tracking/{orderId}`
- `PUT /api/tracking/update` (Admin/Driver)
- `GET /api/publicconfig`

## Security Notes

- Swagger UI is enabled only in Development.
- Auth endpoints are rate-limited.
- JWT signing key strength is enforced at startup.
- Tracking update is restricted to elevated roles.
- Payment verification includes idempotency checks and webhook support.

## Production Recommendations

- Use Azure Key Vault for all secrets.
- Restrict CORS origins to real frontend domains.
- Restrict Google Maps browser key by HTTP referrer.
- Enforce HTTPS end-to-end.
- Add centralized logging/monitoring (App Insights, ELK, etc.).

## Troubleshooting

### Razorpay authentication failed

- Verify `Razorpay:KeyId` and `Razorpay:KeySecret` in user secrets.
- Ensure no extra characters/newlines in secrets.

### Google address autocomplete not loading

- Ensure `GoogleMaps:BrowserKey` exists in API secrets.
- Check Google APIs enabled: Maps JavaScript API + Places API.

### Build locked file errors

- Stop running `SecureCloudEats.Api` process and rebuild.
