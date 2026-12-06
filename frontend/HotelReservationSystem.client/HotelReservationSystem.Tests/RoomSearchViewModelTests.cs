using HotelReservationSystem.Features.Common;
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

    [Fact]
    public async Task Results_LoadForwardsCriteriaAndMapsRooms()
    {
        var roomService = new RecordingRoomService
        {
            Results =
            [
                new RoomSummary(42, "Double", "Harbour Hotel", "Oslo", 2, 125m)
            ]
        };
        var viewModel = new RoomResultsViewModel(roomService);
        var criteria = new SearchCriteria(
            "Oslo",
            new DateTime(2027, 4, 10),
            new DateTime(2027, 4, 13),
            2);

        viewModel.Initialize(criteria);
        await viewModel.LoadAsync();

        Assert.Equal(criteria, roomService.LastCriteria);
        var room = Assert.Single(viewModel.Rooms);
        Assert.Equal("Double room", room.Title);
        Assert.Equal("375 €", room.TotalPrice);
        Assert.Equal("1 room found", viewModel.ResultCount);
        Assert.True(viewModel.IsReady);
    }

    [Fact]
    public async Task Results_NoMatchesEntersEmptyState()
    {
        var viewModel = new RoomResultsViewModel(new RecordingRoomService());
        viewModel.Initialize(new SearchCriteria(
            "Unknown",
            new DateTime(2027, 4, 10),
            new DateTime(2027, 4, 11),
            1));

        await viewModel.LoadAsync();

        Assert.Empty(viewModel.Rooms);
        Assert.True(viewModel.IsEmpty);
        Assert.Null(viewModel.Error);
    }

    [Fact]
    public async Task Results_ApiFailureExposesError()
    {
        var roomService = new RecordingRoomService
        {
            Error = new ApiException("Could not load rooms.")
        };
        var viewModel = new RoomResultsViewModel(roomService);
        viewModel.Initialize(new SearchCriteria(
            "Oslo",
            new DateTime(2027, 4, 10),
            new DateTime(2027, 4, 11),
            2));

        await viewModel.LoadAsync();

        Assert.True(viewModel.HasError);
        Assert.Equal("Could not load rooms.", viewModel.Error);
        Assert.False(viewModel.IsReady);
    }

    private sealed class RecordingRoomService : IRoomService
    {
        public IReadOnlyList<RoomSummary> Results { get; init; } = [];

        public ApiException? Error { get; init; }

        public SearchCriteria? LastCriteria { get; private set; }

        public Task<IReadOnlyList<RoomSummary>> GetRecommendedAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<RoomSummary>>([]);

        public Task<IReadOnlyList<RoomSummary>> SearchAsync(
            string city,
            DateTime checkIn,
            DateTime checkOut,
            int guests,
            CancellationToken cancellationToken = default)
        {
            LastCriteria = new SearchCriteria(city, checkIn, checkOut, guests);
            return Error is not null
                ? Task.FromException<IReadOnlyList<RoomSummary>>(Error)
                : Task.FromResult(Results);
        }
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
