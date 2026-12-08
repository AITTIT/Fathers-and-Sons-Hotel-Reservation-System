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

## Install prerequisites

Install the .NET 10 SDK, the MAUI workload, and the platform prerequisites for
the device or emulator you want to use. The application remains targeted to
.NET 9; the .NET 10 SDK is the build and VS Code project-system host.

```powershell
dotnet workload install maui
dotnet restore .\frontend\HotelReservationSystem.client\HotelReservationSystem.sln
```

Run these commands from the repository root. The backend must also be running as
described above.

For platform setup instructions, including Android SDK/emulator and Xcode
requirements, see the
[MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation).

## Run from the CLI

### Windows

Windows builds are unpackaged, so this is the simplest CLI option:

```powershell
dotnet run --project .\frontend\HotelReservationSystem.client\HotelReservationSystem\HotelReservationSystem.csproj `
  --framework net9.0-windows10.0.19041.0
```

The command builds, starts, and attaches the process. Stop the app with
`Ctrl+C` or by closing its window.

### Android emulator

Start an Android emulator first, then run:

```powershell
dotnet build .\frontend\HotelReservationSystem.client\HotelReservationSystem\HotelReservationSystem.csproj `
  -t:Run -f net9.0-android
```

The app is installed and launched on the running emulator. You can verify that
the emulator is available with `adb devices`. The Android API URL is already
mapped to the development machine through `10.0.2.2`.

### macOS and iOS

Mac Catalyst and iOS builds require macOS with Xcode. To run as a Mac app:

```powershell
dotnet build .\frontend\HotelReservationSystem.client\HotelReservationSystem\HotelReservationSystem.csproj `
  -t:Run -f net9.0-maccatalyst
```

To run on an already booted iOS simulator, obtain its UDID with
`xcrun simctl list devices`, then pass it as the device name:

```powershell
dotnet build .\frontend\HotelReservationSystem.client\HotelReservationSystem\HotelReservationSystem.csproj `
  -t:Run -f net9.0-ios `
  "-p:_DeviceName=:v2:udid=<SIMULATOR-UDID>"
```

### VS Code

CLI startup is optional. The equivalent GUI workflow is to open
`HotelReservationSystem.client/HotelReservationSystem.sln` with the .NET MAUI
extension, select the client project and a target device, and start debugging
from **Run and Debug**.
