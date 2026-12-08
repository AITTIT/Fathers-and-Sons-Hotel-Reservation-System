# Hotel Reservation System

A VAMK DevOps course project for managing hotel information and helping customers
find rooms. The system currently supports account registration and sign-in, room
search, and administration of users, hotels, and rooms. Reservations and payments
are not implemented yet.

**Team Fathers and Sons group members:**
- Tuomas Yli-Korpela e2402259
- Arttu Tikkamäki e2402594
- Teemu Perkiö e2402257
- Tony Thesslund e2101348

## Technology stack

- **Client:** .NET 9 MAUI with C# and CommunityToolkit.Mvvm (MVVM)
- **API:** ASP.NET Core Web API on .NET 9
- **Data:** Entity Framework Core with PostgreSQL by default; MySQL/MariaDB are
  also supported
- **Local services:** Docker Compose

The client communicates with the API over HTTP; the API owns business logic and
database access.

## Quick start

Start the API and PostgreSQL from the repository root:

```powershell
Set-Location .\backend
Copy-Item .env.example .env   # first time only
docker compose up -d --build
```

The API is available at <http://localhost:5047>; interactive API docs are at
<http://localhost:5047/scalar/v1>. The first start seeds demo users and hotel
data. For example, sign in with `customer1@hotel.com` / `hoteldemo`.

To run the MAUI client, install the .NET MAUI workload and the platform tools
for your target device. From the repository root, restore and run the Windows
client:

```powershell
dotnet workload install maui
dotnet restore .\frontend\HotelReservationSystem.client\HotelReservationSystem.sln
dotnet run --project .\frontend\HotelReservationSystem.client\HotelReservationSystem\HotelReservationSystem.csproj `
  --framework net9.0-windows10.0.19041.0
```

The backend must be running before launching the client. The client also targets
Android, iOS, and Mac Catalyst; platform-specific setup and run instructions are
in the [frontend README](frontend/README.md). See the [backend README](backend/README.md)
for API configuration, other database options, tests, and additional run details.
