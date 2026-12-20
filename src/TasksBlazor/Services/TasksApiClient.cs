using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TasksBlazor.Models;

namespace TasksBlazor.Services;

/// <summary>Typed client for the Tasks API. Adds the JWT and turns error responses into <see cref="ApiException"/>.</summary>
public sealed class TasksApiClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;
    private readonly AuthState _auth;

    public TasksApiClient(HttpClient http, AuthState auth)
    {
        _http = http;
        _auth = auth;
    }

    public Task<AuthResponse> LoginAsync(string email, string password) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", new { email, password }, authenticated: false);

    public Task<AuthResponse> RegisterAsync(string email, string password) =>
        SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/register", new { email, password }, authenticated: false);

    public Task<PagedResponse<TaskItem>> GetTasksAsync(TaskState? state, int page, int pageSize)
    {
        var query = $"api/tasks?page={page}&pageSize={pageSize}";
        if (state is not null)
        {
            query += $"&state={state}";
        }

        return SendAsync<PagedResponse<TaskItem>>(HttpMethod.Get, query);
    }

    public Task<TaskItem> CreateAsync(CreateTaskRequest request) =>
        SendAsync<TaskItem>(HttpMethod.Post, "api/tasks", request);

    public Task<TaskItem> UpdateAsync(int id, UpdateTaskRequest request) =>
        SendAsync<TaskItem>(HttpMethod.Put, $"api/tasks/{id}", request);

    public Task DeleteAsync(int id) =>
        SendAsync<object?>(HttpMethod.Delete, $"api/tasks/{id}");

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body = null, bool authenticated = true)
    {
        using var request = new HttpRequestMessage(method, path);

        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: Json);
        }

        if (authenticated && _auth.Token is { } token)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        using var response = await _http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw await ApiException.FromResponseAsync(response);
        }

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default!;
        }

        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }
}
