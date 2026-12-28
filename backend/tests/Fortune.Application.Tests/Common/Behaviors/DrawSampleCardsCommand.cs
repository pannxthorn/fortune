using System.ComponentModel.DataAnnotations;
using Fortune.Domain.Common;
using Mediator;

namespace Fortune.Application.Tests.Common.Behaviors;

// A sample command that stands in for real commands, which arrive in later pull requests.
// Attributes on positional record parameters need the "property:" target, or the validator does not see them.
public sealed record DrawSampleCardsCommand(
    [property: Required] string? Question,
    [property: Range(1, 3)] int CardCount) : ICommand<Result<int>>;
