using System.Net;

namespace Fortune.Api.IntegrationTests.Pipeline;

public sealed class RateLimitingTests
{
    [Fact]
    public async Task GlobalLimit_WhenExceeded_Returns429ProblemWithRetryAfter()
    {
        await using var host = await PipelineTestHost.StartAsync([new("RateLimiting:PermitsPerMinute", "2")]);
        using var client = host.CreateClient();

        (await GetStatusAsync(client, "/test/ok")).ShouldBe(HttpStatusCode.OK);
        (await GetStatusAsync(client, "/test/ok")).ShouldBe(HttpStatusCode.OK);
        using var rejected = await GetAsync(client, "/test/ok");
        var problem = await rejected.ReadProblemAsync();

        rejected.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        rejected.Headers.RetryAfter.ShouldNotBeNull();
        problem.GetString("code").ShouldBe("too_many_requests");
    }

    [Fact]
    public async Task AuthPolicy_IsStricterThanGlobalLimit()
    {
        await using var host = await PipelineTestHost.StartAsync([new("RateLimiting:AuthPermitsPerMinute", "1")]);
        using var client = host.CreateClient();

        (await GetStatusAsync(client, PipelineTestHost.AuthLimited)).ShouldBe(HttpStatusCode.OK);
        (await GetStatusAsync(client, PipelineTestHost.AuthLimited)).ShouldBe(HttpStatusCode.TooManyRequests);
        (await GetStatusAsync(client, "/test/ok")).ShouldBe(HttpStatusCode.OK);
    }

    private static Task<HttpResponseMessage> GetAsync(HttpClient client, string path) =>
        client.GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

    private static async Task<HttpStatusCode> GetStatusAsync(HttpClient client, string path)
    {
        using var response = await GetAsync(client, path);
        return response.StatusCode;
    }
}
