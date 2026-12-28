using System.Net;

namespace Fortune.Api.IntegrationTests;

public sealed class HealthEndpointTests(FortuneApiFactory factory)
{
    [Fact]
    public async Task GetHealth_WhenApiIsRunning_ReturnsOkWithHealthy()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/health", UriKind.Relative), TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        body.ShouldBe("Healthy");
    }
}
