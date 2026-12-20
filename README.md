# Tasks · Blazor WebAssembly

![CI](https://github.com/yuhancano33-blip/tasks-blazor/actions/workflows/ci.yml/badge.svg)

Frontend in **Blazor WebAssembly (.NET 8)** for my [Tasks API](https://github.com/yuhancano33-blip/tasks-api). Full stack in C#: the same language and the same contracts on both sides.

There is also a [Vue 3 version](https://github.com/yuhancano33-blip/tasks-vue) of this frontend, so the two approaches can be compared side by side.

## Features

- Sign up and sign in with JWT; the session is kept in `localStorage` and restored on reload until the token expires
- Create tasks with notes and due date (forms validated with data annotations)
- Change state, delete with an inline confirmation, filter by state, paginate
- Overdue tasks highlighted
- An expired session (401) signs you out and sends you to the sign-in page
- API errors shown in plain words, taken from the API's RFC 7807 problem details

## Structure

```
src/TasksBlazor
├── Models/        DTOs that mirror the API, plus form models with validation
├── Services/
│   ├── TasksApiClient.cs   Typed HttpClient: adds the JWT, maps errors to ApiException
│   ├── AuthState.cs        Session state + localStorage through JS interop
│   └── ApiException.cs     Reads problem details (field errors first, then title)
├── Components/TaskRow.razor
├── Pages/         Login.razor, Tasks.razor
└── Layout/        MainLayout.razor
tests/TasksBlazor.Tests
├── ServicesTests.cs   API client and session (fake HttpMessageHandler and fake JS runtime)
└── TaskRowTests.cs    Component tests with bUnit
```

## Run it

1. Start the [Tasks API](https://github.com/yuhancano33-blip/tasks-api) on `http://localhost:5275` (it allows `http://localhost:5200` through CORS).
2. Run the frontend:

```bash
dotnet run --project src/TasksBlazor
```

Open `http://localhost:5200`. To point to another API, change `ApiBaseUrl` in `src/TasksBlazor/wwwroot/appsettings.json`.

## Tests

```bash
dotnet test
```

12 tests: the API client (token, query string, enum serialization, error messages, 204 responses), session persistence and expiry, and the `TaskRow` component with bUnit (rendering, state change, delete confirmation, overdue logic). CI also publishes the WebAssembly app on every push.

## Author

**Yorlan Marroquín Cano** · .NET Full Stack Developer · Medellín, Colombia
[Portfolio](https://yuhancano33-blip.github.io) · [LinkedIn](https://www.linkedin.com/in/yorlan-cano) · [GitHub](https://github.com/yuhancano33-blip)
