using System.Text.Json;
using Microsoft.JSInterop;
using TasksBlazor.Models;

namespace TasksBlazor.Services;

/// <summary>
/// Holds the signed-in user's JWT and keeps it in localStorage so a page reload does not sign them out.
/// Components subscribe to <see cref="Changed"/> to refresh when the user signs in or out.
/// </summary>
public sealed class AuthState
{
    private const string StorageKey = "tasks-blazor-session";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _js;
    private readonly Func<DateTime> _utcNow;

    public AuthState(IJSRuntime js)
        : this(js, () => DateTime.UtcNow)
    {
    }

    public AuthState(IJSRuntime js, Func<DateTime> utcNow)
    {
        _js = js;
        _utcNow = utcNow;
    }

    public event Action? Changed;

    public AuthResponse? Session { get; private set; }

    public bool IsAuthenticated => Session is not null && Session.ExpiresAt.ToUniversalTime() > _utcNow();

    public string? Token => IsAuthenticated ? Session!.Token : null;

    public async Task InitializeAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var saved = JsonSerializer.Deserialize<AuthResponse>(json, Json);
                Session = saved is not null && saved.ExpiresAt.ToUniversalTime() > _utcNow() ? saved : null;
            }
        }
        catch (Exception ex) when (ex is JSException or JsonException)
        {
            Session = null;
        }
    }

    public async Task SignInAsync(AuthResponse session)
    {
        Session = session;
        try
        {
            await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(session, Json));
        }
        catch (JSException)
        {
            // storage blocked: the session lives in memory only
        }

        Changed?.Invoke();
    }

    public async Task SignOutAsync()
    {
        Session = null;
        try
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
        }
        catch (JSException)
        {
            // nothing stored
        }

        Changed?.Invoke();
    }
}
