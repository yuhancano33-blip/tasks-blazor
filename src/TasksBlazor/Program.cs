using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using TasksBlazor;
using TasksBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// The API URL comes from wwwroot/appsettings.json (ApiBaseUrl).
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5275";
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/") });
builder.Services.AddScoped(sp => new AuthState(sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddScoped<TasksApiClient>();

var host = builder.Build();

// Restore the session saved in localStorage before the first page renders.
await host.Services.GetRequiredService<AuthState>().InitializeAsync();

await host.RunAsync();
