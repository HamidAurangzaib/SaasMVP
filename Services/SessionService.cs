using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using SaasMVP.Models;

namespace SaasMVP.Services;

public interface ISessionService
{
    Task<User?> GetCurrentUserAsync();
    Task SetSessionTokenAsync(string token);
    Task<string?> GetSessionTokenAsync();
    Task ClearSessionAsync();
    event Action? OnAuthStateChanged;
}

public class SessionService : ISessionService
{
    private readonly ProtectedLocalStorage _localStorage;
    private readonly IAuthenticationService _authService;
    private const string TokenKey = "authToken";
    private User? _currentUser;

    public event Action? OnAuthStateChanged;

    public SessionService(ProtectedLocalStorage localStorage, IAuthenticationService authService)
    {
        _localStorage = localStorage;
        _authService = authService;
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        if (_currentUser != null)
        {
            return _currentUser;
        }

        var token = await GetSessionTokenAsync();
        if (string.IsNullOrEmpty(token))
        {
            return null;
        }

        try
        {
            _currentUser = await _authService.GetUserByTokenAsync(token);
        }
        catch (Exception ex)
        {
            // Avoid crashing the Blazor circuit due to transient or concurrency errors.
            Console.WriteLine($"Error resolving current user from token: {ex.Message}");
            // If anything goes wrong, clear the cached user and token so the UI
            // can fall back to an unauthenticated state instead of throwing.
            _currentUser = null;
            try
            {
                await ClearSessionAsync();
            }
            catch
            {
                // Swallow storage errors – auth will simply appear as logged out.
            }
        }

        return _currentUser;
    }

    public async Task SetSessionTokenAsync(string token)
    {
        await _localStorage.SetAsync(TokenKey, token);

        try
        {
            _currentUser = await _authService.GetUserByTokenAsync(token);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating current user after setting token: {ex.Message}");
            _currentUser = null;
        }

        OnAuthStateChanged?.Invoke();
    }

    public async Task<string?> GetSessionTokenAsync()
    {
        try
        {
            var result = await _localStorage.GetAsync<string>(TokenKey);
            return result.Success ? result.Value : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task ClearSessionAsync()
    {
        await _localStorage.DeleteAsync(TokenKey);
        _currentUser = null;
        OnAuthStateChanged?.Invoke();
    }
}

