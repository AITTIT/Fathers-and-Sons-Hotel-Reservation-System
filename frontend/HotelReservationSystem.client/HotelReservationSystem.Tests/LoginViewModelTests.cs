using HotelReservationSystem.Features.Auth;

namespace HotelReservationSystem.Tests;

public sealed class LoginViewModelTests
{
    [Fact]
    public async Task Submit_WithInvalidEmail_DoesNotCallAuthService()
    {
        var auth = new StubAuthService();
        var viewModel = new LoginViewModel(auth) { Email = "not-an-email", Password = "password" };

        await viewModel.SubmitCommand.ExecuteAsync(null);

        Assert.Equal("Enter a valid email address.", viewModel.Error);
        Assert.Equal(0, auth.LoginCallCount);
    }

    [Fact]
    public async Task Submit_WhenLoginFails_ShowsServiceErrorAndStopsBusyState()
    {
        var auth = new StubAuthService
        {
            LoginResult = AuthResult.Fail("Invalid email or password.")
        };
        var viewModel = new LoginViewModel(auth)
        {
            Email = "customer@example.com",
            Password = "password"
        };

        await viewModel.SubmitCommand.ExecuteAsync(null);

        Assert.Equal("Invalid email or password.", viewModel.Error);
        Assert.False(viewModel.IsBusy);
        Assert.True(viewModel.SubmitCommand.CanExecute(null));
    }

    private sealed class StubAuthService : IAuthService
    {
        public SignedInUser? CurrentUser { get; private set; }

        public event EventHandler? CurrentUserChanged;

        public int LoginCallCount { get; private set; }

        public AuthResult LoginResult { get; init; } = AuthResult.Ok();

        public Task<AuthResult> LoginAsync(string email, string password)
        {
            LoginCallCount++;
            return Task.FromResult(LoginResult);
        }

        public Task<AuthResult> RegisterAsync(RegisterDetails details) =>
            Task.FromResult(AuthResult.Ok());

        public Task LogoutAsync()
        {
            CurrentUser = null;
            CurrentUserChanged?.Invoke(this, EventArgs.Empty);
            return Task.CompletedTask;
        }
    }
}
