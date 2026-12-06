namespace HotelReservationSystem.Features.RoomSearch;

public partial class RoomSearchPage : ContentPage
{
    private readonly RoomSearchViewModel _viewModel;

    public RoomSearchPage(RoomSearchViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.SearchSubmitted += OnSearchSubmitted;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    // Responsive card grid: 3 columns on wide windows, fewer on narrow ones / phones.
    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        RoomsLayout.Span = Width switch
        {
            < 700 => 1,
            < 1100 => 2,
            _ => 3,
        };
    }

    private async void OnSearchSubmitted(object? sender, SearchCriteria criteria)
    {
        await Shell.Current.GoToAsync(
            "roomresults",
            new Dictionary<string, object> { ["Criteria"] = criteria });
    }
}
