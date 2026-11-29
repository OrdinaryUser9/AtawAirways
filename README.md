# Ataw Airways - Your №1 Airline Choice!
 
A backend REST API for an airline booking and operations system, built with **.NET 10** and **Clean Architecture**. It covers the full passenger journey (register, search flights, pick a seat, pay, check in) as well as airline operations (fleet, airports, flights, fares, crew) and role-based administration.

---

## Features

**Passengers**
- Registration, login, JWT access tokens and refresh tokens
- Passenger profiles linked to user accounts
- Seat-level booking with travel classes (Economy, Premium Economy, Business, VIP)
- Change seat, change flight, update or cancel a booking, and check in
- Card payments via **Stripe**
- Live seat availability pushed to clients over **SignalR**
- Email notifications for key booking events

**Operations / Admin**
- Aircraft management with automatic seat-map generation from passenger capacity
- Airports, flights, per-class flight fares
- Workers, positions and crew assignment to flights
- Roles and role assignment
- File uploads

**Platform**
- Unpaid bookings expire automatically (background job, every 3 minutes)
- Soft delete with automatic audit dates (`CreatedDate`, `UpdatedDate`, `DeletedDate`)
- Double-booking protection enforced at database level (filtered unique index)
- API versioning (V1 and V2), structured logging, interactive API docs

---

## Tech stack

| Area | Technology |
|---|---|
| Runtime / web | .NET 10, ASP.NET Core Web API, C# |
| Database / ORM | SQL Server, Entity Framework Core 10 (migrations) |
| CQRS / mediator | MediatR |
| Validation | FluentValidation |
| Authentication | JWT Bearer, refresh tokens |
| Real-time | SignalR |
| Payments | Stripe.net |
| Scheduling | Quartz.NET |
| Logging | Serilog (console and SQL Server sinks) |
| API docs | Built-in OpenAPI and Scalar |
| Versioning | Asp.Versioning (URL segment or `X-Version` header) |

## Architecture

```
src/
├── Core/
│   ├── AtawAirwaysApplication.Domain          # Entities, enums, base types
│   └── AtawAirwaysApplication.Application     # Commands, queries, validators, abstractions, result types
├── Infrastructure/
│   ├── AtawAirwaysApplication.Persistence     # DbContext, configurations, repositories, unit of work, JWT provider
│   └── AtawAirwaysApplication.Infrastructure  # Email, Stripe, uploads, Quartz jobs
└── Presentation/
    └── AtawAirwaysApplication.WebAPI          # Controllers (V1/V2), SignalR hub, middleware, Program.cs
```

Dependencies point inward: the Application layer defines interfaces (`IEmailService`, `IPaymentService`, `IFlightNotificationService`, repositories, `IUnitOfWork`) and the outer layers implement them.

**Patterns used:** CQRS, Mediator, Pipeline Behavior (validation), Repository (generic read/write), Unit of Work, Result pattern, Soft Delete, Dependency Injection, Observer (SignalR), Background Job.

## Domain model

- **Identity:** `AppUser` ↔ `AppRole` (many-to-many), optional one-to-one `Passenger`
- **Fleet:** `Aircraft` → `AircraftSeat`
- **Network:** `Airport`, `Flight`, `FlightFare` (price per flight and travel class)
- **People:** `Worker`, `Position`, `CrewMember` (worker-to-flight junction)
- **Sales:** `Booking` (Pending → Confirmed → Cancelled) and `Payment` (Pending, Completed, Failed, Refunded)

---

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local install or Docker)
- A [Stripe](https://stripe.com) test account
- A Gmail account with an [app password](https://support.google.com/accounts/answer/185833) (for outgoing email)

### 1. Clone

```bash
git clone https://github.com/OrdinaryUser9/AtawAirways.git
cd AtawAirways
```

### 2. Start SQL Server (Docker example)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<your-strong-password>" \
  -p 1400:1433 --name ataw-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

### 3. Configure secrets

Do **not** commit real credentials. Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) (or environment variables) for the WebAPI project:

```bash
cd src/Presentation/AtawAirwaysApplication.WebAPI
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1400;Database=AtawAirwaysDb;User Id=sa;Password=<your-strong-password>;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:SecurityKey" "<random string, at least 32 characters>"
dotnet user-secrets set "Email:SenderEmail" "<gmail address>"
dotnet user-secrets set "Email:SenderPassword" "<gmail app password>"
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..."
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..."
```

Other settings in `appsettings.json`:

| Key | Meaning |
|---|---|
| `Jwt:Issuer` / `Jwt:Audience` | Token issuer and audience |
| `Jwt:AccessTokenExpiration` | Access token lifetime, in minutes |
| `Jwt:RefreshTokenExpiration` | Refresh token lifetime, in months |
| `DefaultRoleName` | Role assigned to newly registered users (`User`) |
| `Serilog:*` | Logging sinks and levels |

### 4. Apply migrations

From the repository root, using the Package Manager Console in Visual Studio (default project: `Persistence`) or the CLI:

```bash
dotnet ef database update \
  --project src/Infrastructure/AtawAirwaysApplication.Persistence \
  --startup-project src/Presentation/AtawAirwaysApplication.WebAPI
```

### 5. Run

```bash
dotnet run --project src/Presentation/AtawAirwaysApplication.WebAPI --launch-profile https
```

| URL | Purpose |
|---|---|
| `https://localhost:7196/scalar` | Interactive API reference (Development only) |
| `https://localhost:7196/openapi/v1.json` | OpenAPI document (Development only) |
| `https://localhost:7196/hubs/flight-seat` | SignalR hub |

---

## API overview

Controllers live in `Controllers/V1` (with an additional `Controllers/V2/AuthController`). Version is selected by URL segment or the `X-Version` header; the default is v1.

| Resource | Controller |
|---|---|
| Authentication | `AuthController` (V1, V2) |
| Aircrafts | `AircraftsController` |
| Airports | `AirportsController` |
| Flights | `FlightsController` |
| Flight fares | `FlightFaresController` |
| Passengers | `PassengersController` |
| Bookings | `BookingsController` |
| Payments | `PaymentsController` |
| Workers / Positions | `WorkersController`, `PositionsController` |
| Roles | `RolesController` |
| Uploads | `UploadsController` |

Protected endpoints expect `Authorization: Bearer <access token>`. Access tokens are short-lived; use the refresh-token endpoint to obtain a new one.

### Real-time seat updates (SignalR)

Connect to `/hubs/flight-seat`, then:

| Direction | Method / event | Arguments |
|---|---|---|
| Client → server | `JoinFlightGroup` | `flightNumber` |
| Client → server | `LeaveFlightGroup` | `flightNumber` |
| Server → client | `ReceiveSeatUpdate` | `flightNumber`, `occupiedSeats[]` |

An update is broadcast whenever a booking is created, changed, cancelled or expires.

### Booking and payment flow

1. Create a booking with a seat, travel class, passenger and flight → status **Pending**, seat held.
2. Pay through Stripe (`PaymentMethodId`) → status **Confirmed**.
3. If no payment completes within 15 minutes, the booking is cancelled and the seat released.
4. A confirmed booking can be checked in, and its seat can be changed.

Stripe test cards: `4242 4242 4242 4242` (success), `4000 0000 0000 0002` (declined), `4000 0025 0000 3155` (3D Secure).

---

## Roadmap

- Airport IATA codes
- Proper HTML email templates and a full password-reset flow
- Logging in every command and query handler
- AutoMapper and Redis caching
- Unit and integration tests

## Contributing

Issues and pull requests are welcome. Please keep new features in the existing CQRS structure (`Features/Commands` or `Features/Queries` with a request, handler and validator).
