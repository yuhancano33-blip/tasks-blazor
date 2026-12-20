using System.Net;
using TasksBlazor.Models;
using TasksBlazor.Services;

namespace TasksBlazor.Tests;

public class ServicesTests
{
    private static readonly AuthResponse ValidSession = new("jwt-token", DateTime.UtcNow.AddHours(1), "ana@test.com");

    private static async Task<(TasksApiClient Client, StubHandler Handler, AuthState Auth)> CreateAsync(
        HttpStatusCode status, string? json, bool signedIn = true)
    {
        var handler = new StubHandler(status, json);
        var auth = new AuthState(new FakeLocalStorageJs());
        if (signedIn)
        {
            await auth.SignInAsync(ValidSession);
        }

        var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:5275/") };
        return (new TasksApiClient(http, auth), handler, auth);
    }

    [Fact]
    public async Task GetTasks_SendsBearerToken_AndQuery()
    {
        var (client, handler, _) = await CreateAsync(HttpStatusCode.OK,
            """{"items":[{"id":1,"title":"Ship it","description":null,"state":"InProgress","dueDate":null,"createdAt":"2026-12-01T00:00:00Z","updatedAt":null}],"page":2,"pageSize":6,"totalCount":7}""");

        var result = await client.GetTasksAsync(TaskState.InProgress, page: 2, pageSize: 6);

        Assert.Equal("http://localhost:5275/api/tasks?page=2&pageSize=6&state=InProgress", handler.LastRequest!.RequestUri!.ToString());
        Assert.Equal("Bearer", handler.LastRequest.Headers.Authorization!.Scheme);
        Assert.Equal("jwt-token", handler.LastRequest.Headers.Authorization.Parameter);
        Assert.Equal(TaskState.InProgress, result.Items[0].State);
        Assert.Equal(7, result.TotalCount);
    }

    [Fact]
    public async Task Update_SendsStateAsText()
    {
        var (client, handler, _) = await CreateAsync(HttpStatusCode.OK,
            """{"id":3,"title":"T","description":null,"state":"Done","dueDate":null,"createdAt":"2026-12-01T00:00:00Z","updatedAt":"2026-12-02T00:00:00Z"}""");

        await client.UpdateAsync(3, new UpdateTaskRequest("T", null, null, TaskState.Done));

        Assert.Equal(HttpMethod.Put, handler.LastRequest!.Method);
        Assert.Contains("\"state\":\"Done\"", handler.LastBody);
    }

    [Fact]
    public async Task Login_DoesNotSendAToken()
    {
        var (client, handler, _) = await CreateAsync(HttpStatusCode.OK,
            """{"token":"new","expiresAt":"2030-01-01T00:00:00Z","email":"ana@test.com"}""");

        var session = await client.LoginAsync("ana@test.com", "password123");

        Assert.Null(handler.LastRequest!.Headers.Authorization);
        Assert.Equal("new", session.Token);
    }

    [Fact]
    public async Task ValidationErrors_BecomeReadableMessages()
    {
        var (client, _, _) = await CreateAsync(HttpStatusCode.BadRequest,
            """{"title":"One or more validation errors occurred.","status":400,"errors":{"Title":["The Title field is required."]}}""");

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.CreateAsync(new CreateTaskRequest("", null, null)));

        Assert.Equal(HttpStatusCode.BadRequest, ex.StatusCode);
        Assert.Equal("The Title field is required.", ex.Message);
    }

    [Fact]
    public async Task ProblemTitle_IsUsedWhenThereAreNoFieldErrors()
    {
        var (client, _, _) = await CreateAsync(HttpStatusCode.Conflict, """{"title":"The email is already registered.","status":409}""");

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.RegisterAsync("ana@test.com", "password123"));

        Assert.Equal("The email is already registered.", ex.Message);
    }

    [Fact]
    public async Task Delete_AcceptsNoContent()
    {
        var (client, handler, _) = await CreateAsync(HttpStatusCode.NoContent, null);

        await client.DeleteAsync(5);

        Assert.Equal(HttpMethod.Delete, handler.LastRequest!.Method);
    }

    [Fact]
    public async Task AuthState_SurvivesReload_AndClearsOnSignOut()
    {
        var js = new FakeLocalStorageJs();
        var first = new AuthState(js);
        await first.SignInAsync(ValidSession);

        var afterReload = new AuthState(js);
        await afterReload.InitializeAsync();

        Assert.True(afterReload.IsAuthenticated);
        Assert.Equal("ana@test.com", afterReload.Session!.Email);

        await afterReload.SignOutAsync();
        Assert.Empty(js.Storage);
        Assert.False(afterReload.IsAuthenticated);
    }

    [Fact]
    public async Task AuthState_IgnoresExpiredSessions()
    {
        var js = new FakeLocalStorageJs();
        await new AuthState(js).SignInAsync(ValidSession with { ExpiresAt = DateTime.UtcNow.AddMinutes(10) });

        var later = new AuthState(js, () => DateTime.UtcNow.AddHours(2));
        await later.InitializeAsync();

        Assert.False(later.IsAuthenticated);
        Assert.Null(later.Token);
    }
}
