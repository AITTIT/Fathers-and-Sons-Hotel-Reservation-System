namespace HotelReservationSystem.Features.RoomSearch;

public partial class RoomResultsPage : ContentPage, IQueryAttributable
{
    private readonly RoomResultsViewModel _viewModel;

    public RoomResultsPage(RoomResultsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("Criteria", out var value) || value is not SearchCriteria criteria)
            throw new InvalidOperationException("Room results require search criteria.");

        _viewModel.Initialize(criteria);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        RoomsLayout.Span = Width switch
        {
            < 700 => 1,
            < 1100 => 2,
            _ => 3,
        };
    }

    private async void OnChangeSearch(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");
}
