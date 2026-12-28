using System.Net;

namespace Fortune.Api.IntegrationTests.Pipeline;

/// <summary>
/// docs/02-architecture.md, API conventions: Accept-Language (th / en) selects the reading language.
/// </summary>
public sealed class LanguageSelectionTests : IAsyncLifetime
{
    private PipelineTestHost _host = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        _host = await PipelineTestHost.StartAsync();
        _client = _host.CreateClient();
    }

    [Theory]
    [InlineData("th", "th")]
    [InlineData("en", "en")]
    [InlineData("th-TH", "th")]
    [InlineData("en-US", "en")]
    [InlineData("en-GB,en;q=0.9,th;q=0.8", "en")]
    [InlineData("ja,en;q=0.5", "en")]
    [InlineData("fr-FR", "th")]
    [InlineData(null, "th")]
    public async Task AcceptLanguage_SelectsThaiOrEnglish(string? acceptLanguage, string expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(PipelineTestHost.LanguageEcho, UriKind.Relative));
        if (acceptLanguage is not null)
        {
            request.Headers.TryAddWithoutValidation("Accept-Language", acceptLanguage);
        }

        using var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);
        var language = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        language.ShouldBe(expected);
        response.Content.Headers.ContentLanguage.ShouldBe([expected]);
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _host.DisposeAsync();
    }
}
