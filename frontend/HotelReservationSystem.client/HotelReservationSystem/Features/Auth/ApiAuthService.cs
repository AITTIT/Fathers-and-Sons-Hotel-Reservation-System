using HotelReservationSystem.Features.Common;

namespace HotelReservationSystem.Features.Auth;

/// <summary>Sign-in and registration against the backend's /api/auth endpoints.</summary>
public sealed class ApiAuthService : IAuthService
{
    private readonly ApiClient _api;

    public ApiAuthService(ApiClient api)
    {
        _api = api;
        _api.SessionExpired += (_, _) => SetUser(null);
    }

    public SignedInUser? CurrentUser { get; private set; }

    public event EventHandler? CurrentUserChanged;

    public Task<AuthResult> LoginAsync(string email, string password) => AuthResult.FromAsync(async () =>
    {
        var user = await _api.LoginAsync(email.Trim(), password);
        SetUser(new SignedInUser(user.Email, user.FirstName, user.LastName, Enum.Parse<UserRole>(user.Role)));
    });

    public async Task<AuthResult> RegisterAsync(RegisterDetails details)
    {
        var registered = await AuthResult.FromAsync(() => _api.PostAnonymousAsync("api/auth/register", details));
        // Registering doesn't return tokens, so sign in right after.
        return registered.Succeeded ? await LoginAsync(details.Email, details.Password) : registered;
    }

    public async Task LogoutAsync()
    {
        await _api.LogoutAsync();
        SetUser(null);
    }

    private void SetUser(SignedInUser? user)
    {
        CurrentUser = user;
        CurrentUserChanged?.Invoke(this, EventArgs.Empty);
    }
}
