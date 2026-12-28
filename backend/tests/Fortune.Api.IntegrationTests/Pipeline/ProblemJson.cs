using System.Net.Http.Json;
using System.Text.Json;

namespace Fortune.Api.IntegrationTests.Pipeline;

internal static class ProblemJson
{
    public const string MediaType = "application/problem+json";

    public static async Task<JsonElement> ReadProblemAsync(this HttpResponseMessage response)
    {
        response.Content.Headers.ContentType?.MediaType.ShouldBe(MediaType);

        return await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
    }

    public static string? GetString(this JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) ? value.GetString() : null;
}
