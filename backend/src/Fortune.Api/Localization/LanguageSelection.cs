using System.Globalization;
using Fortune.Domain.Common;
using Microsoft.AspNetCore.Localization;

namespace Fortune.Api.Localization;

/// <summary>
/// Picks th or en from the Accept-Language header and echoes it in Content-Language.
/// Anything else, or no header, falls back to <see cref="LanguageCodes.Default"/>.
/// </summary>
public static class LanguageSelection
{
    public static IServiceCollection AddLanguageSelection(this IServiceCollection services) =>
        services.Configure<RequestLocalizationOptions>(options =>
        {
            // Only the UI culture follows the header. The formatting culture stays invariant, because the
            // Thai culture formats dates in the Buddhist calendar (2569 instead of 2026).
            options.DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture, CultureOf(LanguageCodes.Default));
            options.SupportedCultures = [CultureInfo.InvariantCulture];
            options.SupportedUICultures = [CultureOf(Language.Thai), CultureOf(Language.English)];
            options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
            options.ApplyCurrentCultureToResponseHeaders = true;
        });

    public static IApplicationBuilder UseLanguageSelection(this IApplicationBuilder app) => app.UseRequestLocalization();

    /// <summary>The language chosen for this request. Endpoints pass it on to queries that return reading texts.</summary>
    public static Language GetLanguage(this HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var uiCulture = context.Features.Get<IRequestCultureFeature>()?.RequestCulture.UICulture;
        return LanguageCodes.FromCode(uiCulture?.TwoLetterISOLanguageName);
    }

    private static CultureInfo CultureOf(Language language) => CultureInfo.GetCultureInfo(language.ToCode());
}
