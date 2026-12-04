using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace HotelReservationSystem.Features.Common;

/// <summary>A failed API call, with a message that can be shown to the user.</summary>
public sealed class ApiException(string message, HttpStatusCode? status = null, Exception? inner = null)
    : Exception(message, inner)
{
    public HttpStatusCode? Status { get; } = status;
}

public sealed record ApiUser(int Id, string Email, string FirstName, string LastName, string? Phone, string Role);

/// <summary>
/// The one place that talks HTTP to the backend. Holds the session's tokens (in memory only)
/// and renews the access token when it runs out.
/// </summary>
/// <remarks>No ConfigureAwait(false) here: <see cref="SessionExpired"/> must reach the UI on its own thread.</remarks>
public sealed class ApiClient(HttpClient http)
{
    private const int PageSize = 100; // the API's maximum

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // A refresh token works only once and reusing one ends the session, so token changes happen one at a time.
    private readonly SemaphoreSlim _sessionLock = new(1, 1);

    private Session? _session;

    private sealed record Session(string Token, DateTime ExpiresAtUtc, string RefreshToken, ApiUser User);

    private sealed record Paged<T>(List<T> Items, int Total);

    private sealed record Problem(string? Error, Dictionary<string, string[]>? Errors);

    /// <summary>Raised when the server no longer accepts the session.</summary>
    public event EventHandler? SessionExpired;

    public async Task<ApiUser> LoginAsync(string email, string password)
    {
        await _sessionLock.WaitAsync();
        try
        {
            using var response = await TransmitAsync(HttpMethod.Post, "api/auth/login", new { email, password }, null);
            await EnsureSuccessAsync(response);
            _session = await ReadAsync<Session>(response);
            return _session.User;
        }
        finally
        {
            _sessionLock.Release();
        }
    }

    public async Task LogoutAsync()
    {
        await _sessionLock.WaitAsync();
        try
        {
            var session = _session;
            _session = null;
            if (session is null)
                return;

            using var response = await TransmitAsync(HttpMethod.Post, "api/auth/logout",
                new { refreshToken = session.RefreshToken }, null);
        }
        catch (ApiException)
        {
            // Signed out locally either way; the refresh token expires on its own.
        }
        finally
        {
            _sessionLock.Release();
        }
    }

    /// <summary>Posts without any session handling, for example registration.</summary>
    public async Task PostAnonymousAsync(string path, object body)
    {
        using var response = await TransmitAsync(HttpMethod.Post, path, body, null);
        await EnsureSuccessAsync(response);
    }

    public async Task<T> GetAsync<T>(string path, CancellationToken ct = default)
    {
        using var response = await SendWithSessionAsync(HttpMethod.Get, path, null, ct);
        return await ReadAsync<T>(response);
    }

    /// <summary>Follows the paging of a list endpoint and returns every item.</summary>
    public async Task<List<T>> GetAllAsync<T>(string path, CancellationToken ct = default)
    {
        var separator = path.Contains('?') ? '&' : '?';
        var items = new List<T>();
        for (var page = 1; ; page++)
        {
            var result = await GetAsync<Paged<T>>($"{path}{separator}page={page}&pageSize={PageSize}", ct);
            items.AddRange(result.Items);
            if (result.Items.Count == 0 || items.Count >= result.Total)
                return items;
        }
    }

    public async Task SendAsync(HttpMethod method, string path, object? body = null)
    {
        using var response = await SendWithSessionAsync(method, path, body, CancellationToken.None);
    }

    private async Task<HttpResponseMessage> SendWithSessionAsync(
        HttpMethod method, string path, object? body, CancellationToken ct)
    {
        // Renew ahead of time: public endpoints don't answer 401 to an expired token, they just treat us as a guest.
        if (_session is { } current && current.ExpiresAtUtc <= DateTime.UtcNow.AddSeconds(30))
            await RefreshAsync(current.Token);

        var token = _session?.Token;
        var response = await TransmitAsync(method, path, body, token, ct);
        try
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized && token is not null)
            {
                await RefreshAsync(token);
                response.Dispose();
                response = await TransmitAsync(method, path, body, _session?.Token, ct);
            }

            await EnsureSuccessAsync(response);
            return response;
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private async Task RefreshAsync(string staleToken)
    {
        var expired = false;
        await _sessionLock.WaitAsync();
        try
        {
            // Someone else may have refreshed, or signed out, while we waited.
            if (_session is not { } session || session.Token != staleToken)
                return;

            using var response = await TransmitAsync(HttpMethod.Post, "api/auth/refresh",
                new { refreshToken = session.RefreshToken }, null);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _session = null;
                expired = true;
            }
            else
            {
                await EnsureSuccessAsync(response);
                _session = await ReadAsync<Session>(response);
            }
        }
        finally
        {
            _sessionLock.Release();
        }

        if (expired)
        {
            SessionExpired?.Invoke(this, EventArgs.Empty);
            throw new ApiException("Your session has ended. Please sign in again.", HttpStatusCode.Unauthorized);
        }
    }

    private async Task<HttpResponseMessage> TransmitAsync(
        HttpMethod method, string path, object? body, string? token, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType(), options: Json);
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            return await http.SendAsync(request, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            throw new ApiException("Could not reach the server. Please try again.", inner: ex);
        }
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(Json)
                ?? throw new ApiException("The server sent an empty response.", response.StatusCode);
        }
        catch (JsonException ex)
        {
            throw new ApiException("The server sent an unexpected response.", response.StatusCode, ex);
        }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        Problem? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<Problem>(Json);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // No JSON body (401, 403, 404, 429): fall back to the status code below.
        }

        var message = problem?.Error
            ?? problem?.Errors?.Values.SelectMany(v => v).FirstOrDefault()
            ?? response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Please sign in again.",
                HttpStatusCode.Forbidden => "You are not allowed to do that.",
                HttpStatusCode.NotFound => "That item no longer exists.",
                HttpStatusCode.TooManyRequests => "Too many attempts. Wait a minute and try again.",
                _ => "The server could not complete the request.",
            };
        throw new ApiException(message, response.StatusCode);
    }
}
