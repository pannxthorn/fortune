using Fortune.Api.Errors;
using Fortune.Api.Localization;
using Fortune.Application.Divination.Tarot;
using Fortune.Domain.Divination.Tarot;
using Mediator;

namespace Fortune.Api.Divination;

/// <summary>
/// The endpoints of the Divination module, under <c>/api/divination</c>.
/// </summary>
public static class DivinationEndpoints
{
    public const string TarotDrawsPath = "/api/divination/tarot/draws";

    public static IServiceCollection AddDivination(this IServiceCollection services) =>
        services.AddSingleton(new TarotDrawer(Random.Shared));

    public static IEndpointRouteBuilder MapDivinationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // POST, because every call gives a new random result, so a cache must never answer it.
        endpoints.MapPost(TarotDrawsPath, DrawTarotCardsAsync)
            .WithName("DrawTarotCards")
            .WithTags("Divination")
            .WithSummary("Draws a one-card or three-card spread and returns the readings in the Accept-Language language.")
            .AllowAnonymous()
            .Produces<TarotReading>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        return endpoints;
    }

    private static async Task<IResult> DrawTarotCardsAsync(
        DrawTarotCardsRequest request,
        HttpContext context,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DrawTarotCardsQuery(request.Spread, context.GetLanguage()), cancellationToken);

        context.Response.Headers.CacheControl = "no-store";
        return result.ToHttpResult();
    }
}
