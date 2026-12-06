using HotelReservationSystem.Features.Auth;
using HotelReservationSystem.Features.Common;

namespace HotelReservationSystem.Features.Admin;

/// <summary>Hotel and room administration against the backend's /api/hotels and /api/rooms endpoints.</summary>
public sealed class ApiHotelAdminService(ApiClient api) : IHotelAdminService
{
    public async Task<IReadOnlyList<ManagedHotel>> ListHotelsAsync() =>
        await api.GetAllAsync<ManagedHotel>("api/hotels");

    public async Task<IReadOnlyList<ManagedRoom>> ListRoomsAsync() =>
        await api.GetAllAsync<ManagedRoom>("api/rooms?includeInactive=true");

    public Task<AuthResult> CreateHotelAsync(NewHotel hotel) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Post, "api/hotels", hotel));

    public Task<AuthResult> CreateRoomAsync(NewRoom room) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Post, "api/rooms", room));

    public Task<AuthResult> RemoveRoomAsync(int roomId) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Delete, $"api/rooms/{roomId}"));
}
