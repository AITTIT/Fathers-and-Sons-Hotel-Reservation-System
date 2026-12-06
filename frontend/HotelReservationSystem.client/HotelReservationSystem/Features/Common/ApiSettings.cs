namespace HotelReservationSystem.Features.Common;

/// <summary>Where the backend runs. Defaults match backend/docker-compose.yml.</summary>
public static class ApiSettings
{
    // The Android emulator reaches the development machine through 10.0.2.2, not localhost.
    public static Uri BaseAddress { get; } = new(
        OperatingSystem.IsAndroid() ? "http://10.0.2.2:5047/" : "http://localhost:5047/");
}
