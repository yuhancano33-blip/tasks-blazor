using System.Net;
using System.Text;
using Microsoft.JSInterop;

namespace TasksBlazor.Tests;

/// <summary>Minimal IJSRuntime that emulates localStorage.</summary>
public sealed class FakeLocalStorageJs : IJSRuntime
{
    public Dictionary<string, string> Storage { get; } = new();

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
        InvokeAsync<TValue>(identifier, CancellationToken.None, args);

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
    {
        var key = (string)args![0]!;
        switch (identifier)
        {
            case "localStorage.getItem":
                return new ValueTask<TValue>((TValue)(object?)(Storage.TryGetValue(key, out var value) ? value : null)!);
            case "localStorage.setItem":
                Storage[key] = (string)args[1]!;
                return new ValueTask<TValue>(default(TValue)!);
            case "localStorage.removeItem":
                Storage.Remove(key);
                return new ValueTask<TValue>(default(TValue)!);
            default:
                throw new NotSupportedException(identifier);
        }
    }
}

/// <summary>Returns a canned response and remembers the last request.</summary>
public sealed class StubHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _status;
    private readonly string? _json;

    public StubHandler(HttpStatusCode status, string? json = null)
    {
        _status = status;
        _json = json;
    }

    public HttpRequestMessage? LastRequest { get; private set; }

    public string? LastBody { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;
        LastBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

        var response = new HttpResponseMessage(_status);
        if (_json is not null)
        {
            response.Content = new StringContent(_json, Encoding.UTF8, "application/json");
        }

        return response;
    }
}
