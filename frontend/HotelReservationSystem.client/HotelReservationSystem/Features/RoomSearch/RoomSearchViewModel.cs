using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelReservationSystem.Features.Common;
using HotelReservationSystem.Features.Rooms;

namespace HotelReservationSystem.Features.RoomSearch;

public sealed record SearchCriteria(string City, DateTime CheckIn, DateTime CheckOut, int Guests);

public sealed class RoomSearchViewModel : ObservableObject
{
    private readonly IRoomService _rooms;
    private string _city = "Oslo";
    private DateTime _checkIn = DateTime.Today;
    private DateTime _checkOut = DateTime.Today.AddDays(2);
    private int _guestsIndex = 1;
    private bool _isLoading;
    private string? _error;

    public RoomSearchViewModel(IRoomService rooms)
    {
        _rooms = rooms;
        SearchCommand = new RelayCommand(OnSearch, CanSearch);
    }

    /// <summary>Raised when the user submits the search form.</summary>
    public event EventHandler<SearchCriteria>? SearchSubmitted;

    public IReadOnlyList<string> GuestOptions { get; } =
        Enumerable.Range(1, 6).Select(n => n == 1 ? "1 guest" : $"{n} guests").ToList();

    public ObservableCollection<RoomCardViewModel> RecommendedRooms { get; } = [];

    public RelayCommand SearchCommand { get; }

    public string City
    {
        get => _city;
        set
        {
            if (SetProperty(ref _city, value))
                SearchCommand.NotifyCanExecuteChanged();
        }
    }

    public DateTime CheckIn
    {
        get => _checkIn;
        set
        {
            if (!SetProperty(ref _checkIn, value.Date))
                return;

            OnPropertyChanged(nameof(MinCheckOut));
            if (CheckOut <= _checkIn)
                CheckOut = _checkIn.AddDays(1);
            SearchCommand.NotifyCanExecuteChanged();
        }
    }

    public DateTime CheckOut
    {
        get => _checkOut;
        set
        {
            if (SetProperty(ref _checkOut, value.Date))
                SearchCommand.NotifyCanExecuteChanged();
        }
    }

    public DateTime MinCheckIn => DateTime.Today;

    public DateTime MinCheckOut => CheckIn.AddDays(1);

    public int GuestsIndex
    {
        get => _guestsIndex;
        set => SetProperty(ref _guestsIndex, value < 0 ? 0 : value);
    }

    public string? Error
    {
        get => _error;
        private set
        {
            if (SetProperty(ref _error, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(Error);

    /// <summary>Reloads every time the page is shown, so rooms added or removed elsewhere appear.</summary>
    public async Task LoadAsync()
    {
        if (_isLoading)
            return;

        _isLoading = true;
        Error = null;
        try
        {
            var rooms = await _rooms.GetRecommendedAsync();
            RecommendedRooms.Clear();
            foreach (var room in rooms)
                RecommendedRooms.Add(new RoomCardViewModel(room));
        }
        catch (ApiException ex)
        {
            Error = ex.Message;
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void OnSearch() =>
        SearchSubmitted?.Invoke(this, new SearchCriteria(City.Trim(), CheckIn, CheckOut, GuestsIndex + 1));

    private bool CanSearch() =>
        !string.IsNullOrWhiteSpace(City) &&
        CheckOut > CheckIn;
}
