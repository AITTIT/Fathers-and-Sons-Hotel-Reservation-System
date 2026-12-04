using HotelReservationSystem.Features.Common;

namespace HotelReservationSystem.Features.Auth;

public enum UserRole { Customer, Staff, Admin }

public sealed record SignedInUser(string Email, string FirstName, string LastName, UserRole Role = UserRole.Customer)
{
    public bool IsStaff => Role == UserRole.Staff;

    public bool IsAdmin => Role == UserRole.Admin;

    public string DisplayName => $"{FirstName} {LastName}".Trim();
}

public sealed record RegisterDetails(string Email, string Password, string FirstName, string LastName, string? Phone);

/// <summary>Success or a user-facing error message.</summary>
public sealed record AuthResult(bool Succeeded, string? Error = null)
{
    public static AuthResult Ok() => new(true);
    public static AuthResult Fail(string error) => new(false, error);

    /// <summary>Runs an API call and turns its error, if any, into a failed result.</summary>
    public static async Task<AuthResult> FromAsync(Func<Task> call)
    {
        try
        {
            await call();
            return Ok();
        }
        catch (ApiException ex)
        {
            return Fail(ex.Message);
        }
    }
}

/// <summary>
/// Mirrors the backend's POST /api/auth/login, /api/auth/register and /api/auth/logout.
/// </summary>
public interface IAuthService
{
    SignedInUser? CurrentUser { get; }

    event EventHandler? CurrentUserChanged;

    Task<AuthResult> LoginAsync(string email, string password);

    Task<AuthResult> RegisterAsync(RegisterDetails details);

    Task LogoutAsync();
}
