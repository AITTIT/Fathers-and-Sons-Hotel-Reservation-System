using HotelReservationSystem.Features.Common;

namespace HotelReservationSystem.Features.Rooms;

/// <summary>Room search against the backend. Dates are ignored until the API has reservations.</summary>
public sealed class ApiRoomService(ApiClient api) : IRoomService
{
    private const int RecommendedCount = 6;

    private sealed record Hotel(int Id, string Name, string City);

    private sealed record Room(int Id, int HotelId, string RoomType, int Capacity, decimal PricePerNight);

    public async Task<IReadOnlyList<RoomSummary>> GetRecommendedAsync(CancellationToken cancellationToken = default)
    {
        var hotels = await api.GetAllAsync<Hotel>("api/hotels", cancellationToken);
        var rooms = await api.GetAllAsync<Room>("api/rooms", cancellationToken);
        // One of each kind per hotel, so the cards aren't all the same room.
        return Summaries(rooms, hotels).DistinctBy(r => (r.HotelName, r.RoomType)).Take(RecommendedCount).ToList();
    }

    public async Task<IReadOnlyList<RoomSummary>> SearchAsync(
        string city, DateTime checkIn, DateTime checkOut, int guests,
        CancellationToken cancellationToken = default)
    {
        var hotels = await api.GetAllAsync<Hotel>(
            $"api/hotels?city={Uri.EscapeDataString(city.Trim())}", cancellationToken);
        var rooms = new List<Room>();
        foreach (var hotel in hotels)
            rooms.AddRange(await api.GetAllAsync<Room>(
                $"api/rooms?hotelId={hotel.Id}&minCapacity={guests}", cancellationToken));
        return Summaries(rooms, hotels).ToList();
    }

    // Rooms only carry the hotel's id; the name and city come from the hotel list.
    private static IEnumerable<RoomSummary> Summaries(IEnumerable<Room> rooms, IEnumerable<Hotel> hotels) =>
        from room in rooms
        join hotel in hotels on room.HotelId equals hotel.Id
        select new RoomSummary(room.Id, room.RoomType, hotel.Name, hotel.City, room.Capacity, room.PricePerNight);
}
