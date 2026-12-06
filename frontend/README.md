# MAUI client

The client uses .NET 9 MAUI and CommunityToolkit.Mvvm. Sign-in, registration,
room search, user administration and hotel/room administration call the backend
API. The staff dashboard still shows static data, because the API has no
reservations yet.

## Start the backend first

From `backend`, run `docker compose up -d --build` (see the
[backend README](../backend/README.md)). Demo logins:

| Email | Password | Role |
| --- | --- | --- |
| `admin@hotel.com` | `hoteladmin` | Admin |
| `staff@hotel.com` | `hoteldemo` | Staff |
| `customer1@hotel.com` | `hoteldemo` | Customer |

The app expects the API at `http://localhost:5047` (`http://10.0.2.2:5047` in the
Android emulator). Change it in `Features/Common/ApiSettings.cs`. A physical phone
needs the development machine's network address there. Plain HTTP is for local
development only; Android allows it only in Debug builds.

You are signed out when the app closes, because tokens are kept in memory only.

## Run

Install the .NET 9 SDK and the MAUI workload (`dotnet workload install maui`),
along with the platform prerequisites for your target device. Open
`HotelReservationSystem.client/HotelReservationSystem.sln` in Visual Studio or
VS Code with the .NET MAUI extension, select the client project and a device or
emulator, then start debugging.

For platform setup instructions, see the
[MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation).