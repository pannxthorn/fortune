using System.Net;
using Microsoft.Net.Http.Headers;

namespace Fortune.Api.IntegrationTests.Pipeline;

/// <summary>
/// docs/02-architecture.md, CORS: the API accepts calls from the Tauri app in every environment,
/// and from the Angular dev server in Development only.
/// </summary>
public sealed class CorsTests
{
    private const string Development = "Development";
    private const string Production = "Production";

    [Theory]
    [InlineData(Development, "http://tauri.localhost", true)]
    [InlineData(Development, "tauri://localhost", true)]
    [InlineData(Development, "http://localhost:4200", true)]
    [InlineData(Development, "https://example.com", false)]
    [InlineData(Production, "http://tauri.localhost", true)]
    [InlineData(Production, "tauri://localhost", true)]
    [InlineData(Production, "http://localhost:4200", false)]
    [InlineData(Production, "https://tauri.localhost", false)]
    [InlineData(Production, "https://example.com", false)]
    public async Task Preflight_AllowsOnlyTheAppOrigins(string environment, string origin, bool isAllowed)
    {
        await using var host = await PipelineTestHost.StartAsync(environment: environment);
        using var client = host.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, new Uri(PipelineTestHost.JsonBody, UriKind.Relative));
        request.Headers.Add(HeaderNames.Origin, origin);
        request.Headers.Add(HeaderNames.AccessControlRequestMethod, "POST");
        request.Headers.Add(HeaderNames.AccessControlRequestHeaders, "content-type,accept-language");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        AllowedOrigin(response).ShouldBe(isAllowed ? origin : null);
    }

    [Theory]
    [InlineData(PipelineTestHost.LanguageEcho, HttpStatusCode.OK)]
    [InlineData(PipelineTestHost.Thrown, HttpStatusCode.InternalServerError)]
    [InlineData("/test/unknown-route", HttpStatusCode.NotFound)]
    public async Task Response_FromAppOrigin_CarriesCorsHeadersEvenOnErrors(string path, HttpStatusCode expectedStatus)
    {
        await using var host = await PipelineTestHost.StartAsync(environment: Production);
        using var client = host.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(path, UriKind.Relative));
        request.Headers.Add(HeaderNames.Origin, "http://tauri.localhost");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(expectedStatus);
        AllowedOrigin(response).ShouldBe("http://tauri.localhost");
    }

    [Fact]
    public async Task Response_WhenRateLimited_LetsTheAppReadRetryAfter()
    {
        await using var host = await PipelineTestHost.StartAsync(
            [new("RateLimiting:PermitsPerMinute", "1")],
            Production);
        using var client = host.CreateClient();

        using var allowed = await SendFromAppAsync(client);
        using var response = await SendFromAppAsync(client);

        response.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        AllowedOrigin(response).ShouldBe("http://tauri.localhost");
        ExposedHeaders(response).ShouldContain(HeaderNames.RetryAfter, StringComparer.Ordinal);
    }

    private static async Task<HttpResponseMessage> SendFromAppAsync(HttpClient client)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(PipelineTestHost.LanguageEcho, UriKind.Relative));
        request.Headers.Add(HeaderNames.Origin, "http://tauri.localhost");

        return await client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private static string? AllowedOrigin(HttpResponseMessage response) =>
        response.Headers.TryGetValues(HeaderNames.AccessControlAllowOrigin, out var values) ? values.Single() : null;

    private static IEnumerable<string> ExposedHeaders(HttpResponseMessage response) =>
        response.Headers.TryGetValues(HeaderNames.AccessControlExposeHeaders, out var values)
            ? values.SelectMany(value => value.Split(',', StringSplitOptions.TrimEntries))
            : [];
}
