using System.Net;
using System.Text.Json;

namespace TasksBlazor.Services;

/// <summary>An unsuccessful API response, with a message taken from the RFC 7807 problem details.</summary>
public sealed class ApiException : Exception
{
    public ApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }

    public static async Task<ApiException> FromResponseAsync(HttpResponseMessage response)
    {
        var message = $"Request failed ({(int)response.StatusCode}).";

        try
        {
            var body = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(body))
            {
                using var document = JsonDocument.Parse(body);
                var root = document.RootElement;

                // Validation problems: show the first field error, it is more useful than the generic title.
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var first = errors.EnumerateObject()
                        .SelectMany(field => field.Value.ValueKind == JsonValueKind.Array ? field.Value.EnumerateArray() : Enumerable.Empty<JsonElement>())
                        .FirstOrDefault(e => e.ValueKind == JsonValueKind.String);

                    if (first.ValueKind == JsonValueKind.String)
                    {
                        return new ApiException(response.StatusCode, first.GetString()!);
                    }
                }

                if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                {
                    message = title.GetString()!;
                }
            }
        }
        catch (JsonException)
        {
            // not JSON: keep the generic message
        }

        return new ApiException(response.StatusCode, message);
    }
}
