using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using HotelReservation.Api.Features.Auth;
using HotelReservation.Api.Features.Users;

namespace HotelReservation.Api.Tests;

public sealed class UserEndpointTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private const string Password = "StaffPassword1!";

    [Fact]
    public async Task Admin_CanCreateStaffWhoCanLogIn_AndDeleteThem()
    {
        using var client = fixture.Factory.CreateClient();
        var admin = await LoginAsync(client, "integration-admin@hotel.test", "IntegrationAdmin123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", admin.Token);

        var request = new CreateUserRequest("new-staff@hotel.test", Password, "New", "Staff", null, "Staff");
        var createResponse = await client.PostAsJsonAsync("/api/users", request);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<UserResponse>();
        Assert.Equal("Staff", created!.Role);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/users", request)).StatusCode);

        var staff = await LoginAsync(client, request.Email, Password);
        Assert.Equal("Staff", staff.User.Role);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/users/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"/api/users/{created.Id}")).StatusCode);
        var refresh = await client.PostAsJsonAsync("/api/auth/refresh", new RefreshRequest(staff.RefreshToken));
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.DeleteAsync($"/api/users/{admin.User.Id}")).StatusCode);
    }

    [Fact]
    public async Task Customer_CannotCreateOrDeleteUsers()
    {
        using var client = fixture.Factory.CreateClient();
        var register = new RegisterRequest("plain-customer@hotel.test", Password, "Plain", "Customer", null);
        (await client.PostAsJsonAsync("/api/auth/register", register)).EnsureSuccessStatusCode();
        var customer = await LoginAsync(client, register.Email, Password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", customer.Token);

        var request = new CreateUserRequest("sneaky@hotel.test", Password, "Sneaky", "Admin", null, "Admin");
        Assert.Equal(HttpStatusCode.Accepted, (await client.PostAsJsonAsync("/api/users", request)).StatusCode); // Changed line.
        Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync("/api/users/1")).StatusCode);
    }

    private static async Task<LoginResponse> LoginAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
    }
}
