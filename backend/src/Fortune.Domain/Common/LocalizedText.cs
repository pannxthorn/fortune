namespace Fortune.Domain.Common;

/// <summary>
/// One text in every language the app supports, so the app can switch language without asking again.
/// </summary>
public sealed record LocalizedText(string Th, string En);
