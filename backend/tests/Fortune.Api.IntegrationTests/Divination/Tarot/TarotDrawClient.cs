using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fortune.Api.Divination;
using Fortune.Application.Divination.Tarot;

namespace Fortune.Api.IntegrationTests.Divination.Tarot;

/// <summary>Sends draw requests the way the app does, without signing in.</summary>
internal static class TarotDrawClient
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    };

    public static Task<HttpResponseMessage> PostDrawAsync(this HttpClient client, string body, string? language)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, new Uri(DivinationEndpoints.TarotDrawsPath, UriKind.Relative))
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json"),
        };
        if (language is not null)
        {
            request.Headers.TryAddWithoutValidation("Accept-Language", language);
        }

        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    public static async Task<TarotReading> ReadReadingAsync(this HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<TarotReading>(JsonOptions, TestContext.Current.CancellationToken)
        ?? throw new InvalidOperationException("The response body is empty.");
}
