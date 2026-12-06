using HotelReservationSystem.Features.Auth;
using HotelReservationSystem.Features.Common;

namespace HotelReservationSystem.Features.Admin;

/// <summary>User administration against the backend's /api/users endpoints, which enforce the rules.</summary>
public sealed class ApiUserAdminService(ApiClient api) : IUserAdminService
{
    public async Task<IReadOnlyList<ManagedUser>> ListAsync() =>
        (await api.GetAllAsync<ApiUser>("api/users"))
            .Select(u => new ManagedUser(u.Id, u.Email, u.FirstName, u.LastName, u.Phone, Enum.Parse<UserRole>(u.Role)))
            .ToList();

    public Task<AuthResult> CreateStaffAsync(NewStaffAccount account) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Post, "api/users", new
        {
            account.Email,
            account.Password,
            account.FirstName,
            account.LastName,
            Role = nameof(UserRole.Staff),
        }));

    // The update replaces the whole profile, so everything else is sent back unchanged.
    public Task<AuthResult> ChangeRoleAsync(ManagedUser user, UserRole role) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Put, $"api/users/{user.Id}", new
        {
            user.Email,
            user.FirstName,
            user.LastName,
            user.Phone,
            Role = role.ToString(),
        }));

    public Task<AuthResult> ResetPasswordAsync(int userId, string newPassword) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Post, $"api/users/{userId}/change-password", new { newPassword }));

    public Task<AuthResult> RemoveAsync(int userId) => AuthResult.FromAsync(() =>
        api.SendAsync(HttpMethod.Delete, $"api/users/{userId}"));
}
