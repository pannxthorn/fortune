using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace Fortune.Api.IntegrationTests;

/// <summary>
/// docs/02-architecture.md, API conventions: the OpenAPI document and Scalar UI exist in Development only.
/// </summary>
public sealed class ApiDocsTests(FortuneApiFactory factory)
{
    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/scalar")]
    public async Task ApiDocs_InDevelopment_AreServed(string path)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/scalar")]
    public async Task ApiDocs_InProduction_AreNotFound(string path)
    {
        await using var production = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));
        using var client = production.CreateClient();

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
