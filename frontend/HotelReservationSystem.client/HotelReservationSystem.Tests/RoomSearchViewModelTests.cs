using HotelReservationSystem.Features.RoomSearch;
using HotelReservationSystem.Features.Rooms;

namespace HotelReservationSystem.Tests;

public sealed class RoomSearchViewModelTests
{
    [Fact]
    public void Search_SubmitsTrimmedCityAndSelectedValues()
    {
        var viewModel = new RoomSearchViewModel(new StubRoomService())
        {
            City = "  Helsinki ",
            CheckIn = new DateTime(2026, 8, 10),
            CheckOut = new DateTime(2026, 8, 13),
            GuestsIndex = 3
        };
        SearchCriteria? submitted = null;
        viewModel.SearchSubmitted += (_, criteria) => submitted = criteria;

        viewModel.SearchCommand.Execute(null);

        Assert.Equal(
            new SearchCriteria("Helsinki", new DateTime(2026, 8, 10), new DateTime(2026, 8, 13), 4),
            submitted);
    }

    private sealed class StubRoomService : IRoomService
    {
        public Task<IReadOnlyList<RoomSummary>> GetRecommendedAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RoomSummary>>([]);

        public Task<IReadOnlyList<RoomSummary>> SearchAsync(
            string city,
            DateTime checkIn,
            DateTime checkOut,
            int guests,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RoomSummary>>([]);
    }
}
