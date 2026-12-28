using System.Net;
using System.Text;

namespace Fortune.Api.IntegrationTests.Pipeline;

/// <summary>
/// A request the endpoint cannot bind (broken JSON, a value of the wrong type) is the client's mistake,
/// so it is a 400 in every environment, never a 500.
/// </summary>
public sealed class BadRequestTests
{
    public static TheoryData<string> Environments => ["Development", "Production"];

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task BrokenJsonBody_Returns400BadRequest(string environment)
    {
        await using var host = await PipelineTestHost.StartAsync(environment: environment);
        using var client = host.CreateClient();
        using var content = new StringContent("{\"cardName\":", Encoding.UTF8, "application/json");

        using var response = await client.PostAsync(new Uri(PipelineTestHost.JsonBody, UriKind.Relative), content, TestContext.Current.CancellationToken);

        await ShouldBeBadRequestAsync(response);
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task QueryValueOfWrongType_Returns400BadRequest(string environment)
    {
        await using var host = await PipelineTestHost.StartAsync(environment: environment);
        using var client = host.CreateClient();

        using var response = await client.GetAsync(new Uri("/test/query?count=three", UriKind.Relative), TestContext.Current.CancellationToken);

        await ShouldBeBadRequestAsync(response);
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task MissingQueryValue_Returns400BadRequest(string environment)
    {
        await using var host = await PipelineTestHost.StartAsync(environment: environment);
        using var client = host.CreateClient();

        using var response = await client.GetAsync(new Uri("/test/query", UriKind.Relative), TestContext.Current.CancellationToken);

        await ShouldBeBadRequestAsync(response);
    }

    private static async Task ShouldBeBadRequestAsync(HttpResponseMessage response)
    {
        var problem = await response.ReadProblemAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.GetString("code").ShouldBe("bad_request");
    }
}
