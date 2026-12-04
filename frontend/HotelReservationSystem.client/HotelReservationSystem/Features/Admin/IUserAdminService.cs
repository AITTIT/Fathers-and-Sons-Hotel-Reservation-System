using HotelReservationSystem.Features.Auth;

namespace HotelReservationSystem.Features.Admin;

public sealed record ManagedUser(int Id, string Email, string FirstName, string LastName, string? Phone, UserRole Role)
{
    public string DisplayName => $"{FirstName} {LastName}".Trim();
}

public sealed record NewStaffAccount(string Email, string FirstName, string LastName, string Password);

/// <summary>
/// User administration for admins, backed by the /api/users endpoints.
/// </summary>
public interface IUserAdminService
{
    Task<IReadOnlyList<ManagedUser>> ListAsync();

    Task<AuthResult> CreateStaffAsync(NewStaffAccount account);

    Task<AuthResult> ChangeRoleAsync(ManagedUser user, UserRole role);

    Task<AuthResult> ResetPasswordAsync(int userId, string newPassword);

    Task<AuthResult> RemoveAsync(int userId);
}
