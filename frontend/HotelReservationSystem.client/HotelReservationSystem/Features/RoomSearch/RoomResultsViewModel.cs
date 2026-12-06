using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelReservationSystem.Features.Common;
using HotelReservationSystem.Features.Rooms;

namespace HotelReservationSystem.Features.RoomSearch;

public sealed class RoomResultsViewModel : ObservableObject
{
    private readonly IRoomService _rooms;
    private SearchCriteria? _criteria;
    private bool _isLoading;
    private string? _error;

    public RoomResultsViewModel(IRoomService rooms)
    {
        _rooms = rooms;
        RetryCommand = new AsyncRelayCommand(LoadAsync, () => !_isLoading);
    }

    public ObservableCollection<RoomCardViewModel> Rooms { get; } = [];

    public IAsyncRelayCommand RetryCommand { get; }

    public bool HasCriteria => _criteria is not null;

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                OnPropertyChanged(nameof(IsReady));
                OnPropertyChanged(nameof(IsEmpty));
                RetryCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool IsReady => !IsLoading && !HasError;

    public string? Error
    {
        get => _error;
        private set
        {
            if (SetProperty(ref _error, value))
            {
                OnPropertyChanged(nameof(HasError));
                OnPropertyChanged(nameof(IsReady));
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(Error);

    public bool IsEmpty => IsReady && Rooms.Count == 0;

    public string Heading => _criteria is null ? "Room results" : $"Rooms in {_criteria.City}";

    public string SearchSummary => _criteria is null
        ? string.Empty
        : $"{_criteria.CheckIn:dd MMM yyyy} – {_criteria.CheckOut:dd MMM yyyy} · " +
          $"{_criteria.Guests} {(_criteria.Guests == 1 ? "guest" : "guests")}";

    public string ResultCount => Rooms.Count == 1 ? "1 room found" : $"{Rooms.Count} rooms found";

    public int Nights => _criteria is null ? 0 : (_criteria.CheckOut - _criteria.CheckIn).Days;

    public void Initialize(SearchCriteria criteria)
    {
        if (string.IsNullOrWhiteSpace(criteria.City))
            throw new ArgumentException("A city is required.", nameof(criteria));
        if (criteria.CheckOut <= criteria.CheckIn)
            throw new ArgumentException("Check-out must be after check-in.", nameof(criteria));
        if (criteria.Guests < 1)
            throw new ArgumentOutOfRangeException(nameof(criteria), "At least one guest is required.");

        _criteria = criteria;
        Rooms.Clear();
        Error = null;
        OnPropertyChanged(nameof(HasCriteria));
        OnPropertyChanged(nameof(Heading));
        OnPropertyChanged(nameof(SearchSummary));
        OnPropertyChanged(nameof(ResultCount));
        OnPropertyChanged(nameof(Nights));
    }

    public async Task LoadAsync()
    {
        if (_criteria is null || IsLoading)
            return;

        IsLoading = true;
        Error = null;
        try
        {
            var rooms = await _rooms.SearchAsync(
                _criteria.City,
                _criteria.CheckIn,
                _criteria.CheckOut,
                _criteria.Guests);

            Rooms.Clear();
            foreach (var room in rooms)
                Rooms.Add(new RoomCardViewModel(room, Nights));
            OnPropertyChanged(nameof(ResultCount));
            OnPropertyChanged(nameof(IsEmpty));
        }
        catch (ApiException ex)
        {
            Error = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }
}
