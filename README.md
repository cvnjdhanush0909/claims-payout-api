# Claims Payout API

[![CI](https://github.com/cvnjdhanush0909/claims-payout-api/actions/workflows/ci.yml/badge.svg)](https://github.com/cvnjdhanush0909/claims-payout-api/actions/workflows/ci.yml)

A REST API that prevents insurance claims from being overpaid or paid twice.
This is a personal learning project and uses invented data.

## Business rules

- A claim starts as `Submitted` and can be approved once, up to the claimed amount.
- Payouts are allowed only on approved claims.
- Total payouts cannot exceed the approved amount. A fully paid claim becomes `Paid`.
- Each payment reference can be used only once.
- Amounts must be positive with at most 2 decimal places.

## Tech stack

C#, ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server, xUnit, SQLite (tests only), Swagger UI, GitHub Actions.

## Endpoints

| Method and path | Purpose |
| --- | --- |
| `POST /api/claims` | Create a claim |
| `GET /api/claims/{id}` | Get one claim |
| `POST /api/claims/{id}/approve` | Approve an amount |
| `POST /api/claims/{id}/payouts` | Record a payout |
| `GET /api/reports/payouts?from=&to=` | Payout count and total per day (UTC) |

Errors: `400` invalid input, `404` claim not found, `409` conflict (such as a reused reference), `422` business rule broken.

## Example

`POST /api/claims/1/payouts` on a claim approved for 800:

```json
{ "amount": 900, "reference": "PAY-001" }
```

The response is `422` with the title `Total payouts cannot exceed the approved amount.`

## Run locally

You need the .NET 10 SDK and SQL Server.

```powershell
git clone https://github.com/cvnjdhanush0909/claims-payout-api.git
cd claims-payout-api\src\ClaimsPayout.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=YOUR_SERVER;Database=YOUR_DATABASE;Trusted_Connection=True;TrustServerCertificate=True"
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet ef database update
dotnet run --launch-profile http
```

Then open `http://localhost:5211/swagger`.

## Run tests

From the repository root:

```powershell
dotnet test
```

The tests use an in-memory SQLite database, so SQL Server is not needed.

## Design decisions

- Payout rules live in the `Claim` model, so they can be tested without a database.
- A repeated reference is checked in the controller. A unique database index also blocks it if two requests arrive together.
- A version field on each claim is a concurrency token, so two simultaneous updates to one claim cannot both succeed.

## Limitations

- No authentication. Not for production use.
- Simultaneous requests are not covered by automated tests.

## License

MIT
