using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MyFirstApi.Web.Models;

namespace MyFirstApi.Web.Services;

public class AuthSessionService
{
    private const string StorageKey = "myfirstapi_auth_session";
    private readonly ProtectedSessionStorage _sessionStorage;

    public AuthSessionService(ProtectedSessionStorage sessionStorage)
    {
        _sessionStorage = sessionStorage;
    }

    public string? Token { get; private set; }
    public string? UserName { get; private set; }
    public string? Email { get; private set; }
    public string? Role { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public bool IsInitialized { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(Token) &&
        (!ExpiresAt.HasValue || ExpiresAt.Value > DateTime.UtcNow);

    public bool IsAdmin =>
        IsAuthenticated &&
        string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

    public bool CanViewStudents =>
        IsAuthenticated &&
        (string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(Role, "User", StringComparison.OrdinalIgnoreCase));

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (IsInitialized)
        {
            return;
        }

        try
        {
            var result = await _sessionStorage.GetAsync<StoredSession>(StorageKey);
            if (result.Success && result.Value is not null)
            {
                if (result.Value.ExpiresAt > DateTime.UtcNow &&
                    !string.IsNullOrWhiteSpace(result.Value.Token))
                {
                    Token = result.Value.Token;
                    UserName = result.Value.UserName;
                    Email = result.Value.Email;
                    Role = result.Value.Role;
                    ExpiresAt = result.Value.ExpiresAt;
                }
                else
                {
                    await _sessionStorage.DeleteAsync(StorageKey);
                }
            }
        }
        catch
        {
            // Ignore during prerendering or if protected storage cannot be unprotected.
        }
        finally
        {
            IsInitialized = true;
            OnChange?.Invoke();
        }
    }

    public async Task SetSessionAsync(LoginResponse response)
    {
        Token = response.Token;
        UserName = response.UserName;
        Email = response.Email;
        Role = response.Role;
        ExpiresAt = response.ExpiresAt;
        IsInitialized = true;

        try
        {
            await _sessionStorage.SetAsync(StorageKey, new StoredSession
            {
                Token = response.Token,
                UserName = response.UserName,
                Email = response.Email,
                Role = response.Role,
                ExpiresAt = response.ExpiresAt
            });
        }
        catch
        {
            // Keep in-memory session even if browser storage is unavailable.
        }

        OnChange?.Invoke();
    }

    public async Task ClearSessionAsync()
    {
        Token = null;
        UserName = null;
        Email = null;
        Role = null;
        ExpiresAt = null;

        try
        {
            await _sessionStorage.DeleteAsync(StorageKey);
        }
        catch
        {
            // Ignore storage errors on sign-out.
        }

        OnChange?.Invoke();
    }

    private sealed class StoredSession
    {
        public string Token { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
