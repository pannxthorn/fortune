using System.Net;
using Fortune.Domain.Common;

namespace Fortune.Api.IntegrationTests.Pipeline;

/// <summary>
/// docs/02-architecture.md, API conventions: every error is ProblemDetails (RFC 9457) with a "code" extension.
/// </summary>
public sealed class ErrorFormatTests : IAsyncLifetime
{
    private PipelineTestHost _host = null!;
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        _host = await PipelineTestHost.StartAsync();
        _client = _host.CreateClient();
    }

    [Theory]
    [InlineData(ErrorType.Unauthorized, HttpStatusCode.Unauthorized, "membership.sign_in_failed", "Unauthorized")]
    [InlineData(ErrorType.Forbidden, HttpStatusCode.Forbidden, "billing.subscription_required", "Forbidden")]
    [InlineData(ErrorType.NotFound, HttpStatusCode.NotFound, "divination.card_not_found", "Not Found")]
    [InlineData(ErrorType.Conflict, HttpStatusCode.Conflict, "billing.event_already_processed", "Conflict")]
    public async Task FailedResult_BecomesProblemDetailsWithCode(ErrorType type, HttpStatusCode status, string code, string title)
    {
        using var response = await GetAsync(PipelineTestHost.FailurePath(type));
        var problem = await response.ReadProblemAsync();

        response.StatusCode.ShouldBe(status);
        problem.GetProperty("status").GetInt32().ShouldBe((int)status);
        problem.GetString("title").ShouldBe(title);
        problem.GetString("code").ShouldBe(code);
        problem.GetString("detail").ShouldNotBeNullOrWhiteSpace();
        problem.GetString("type").ShouldStartWith("https://tools.ietf.org/html/rfc9110#section-15.");
        problem.GetString("traceId").ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task ValidationError_ListsFieldErrorsInCamelCase()
    {
        using var response = await GetAsync(PipelineTestHost.FailurePath(ErrorType.Validation));
        var problem = await response.ReadProblemAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.GetString("code").ShouldBe("validation_failed");
        var errors = problem.GetProperty("errors");
        errors.GetProperty("birthDate")[0].GetString().ShouldBe("The BirthDate field is required.");
    }

    [Fact]
    public async Task SuccessfulResult_ReturnsOkWithValue()
    {
        using var response = await GetAsync("/test/ok");
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        body.ShouldBe("""{"cardName":"The Sun"}""");
    }

    [Fact]
    public async Task UnhandledException_Returns500WithoutExceptionDetails()
    {
        using var response = await GetAsync(PipelineTestHost.Thrown);
        var problem = await response.ReadProblemAsync();
        var raw = problem.GetRawText();

        response.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        problem.GetString("code").ShouldBe("internal_error");
        problem.GetString("traceId").ShouldNotBeNullOrWhiteSpace();
        raw.ShouldNotContain("secret connection string");
        raw.ShouldNotContain("InvalidOperationException");
    }

    [Fact]
    public async Task UnknownRoute_Returns404ProblemDetails()
    {
        using var response = await GetAsync("/no-such-route");
        var problem = await response.ReadProblemAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        problem.GetString("code").ShouldBe("not_found");
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _host.DisposeAsync();
    }

    private Task<HttpResponseMessage> GetAsync(string path) =>
        _client.GetAsync(new Uri(path, UriKind.Relative), TestContext.Current.CancellationToken);
}
