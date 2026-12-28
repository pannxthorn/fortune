using Fortune.Domain.Common;

namespace Fortune.Domain.Tests.Common;

public sealed class LanguageCodesTests
{
    [Theory]
    [InlineData("th", Language.Thai)]
    [InlineData("en", Language.English)]
    [InlineData("ja", Language.Thai)]
    [InlineData("", Language.Thai)]
    [InlineData(null, Language.Thai)]
    public void FromCode_ReturnsLanguageOrThaiByDefault(string? code, Language expected)
    {
        var language = LanguageCodes.FromCode(code);

        language.ShouldBe(expected);
    }

    [Theory]
    [InlineData(Language.Thai, "th")]
    [InlineData(Language.English, "en")]
    public void ToCode_ReturnsIsoCode(Language language, string expected)
    {
        var code = language.ToCode();

        code.ShouldBe(expected);
    }
}
