using System.ComponentModel.DataAnnotations;
using Fortune.Domain.Common;
using Mediator;

namespace Fortune.Application.Tests.Common.Behaviors;

public sealed record SaveSampleBirthTimeCommand(TimeOnly? BirthTime, bool IsBirthTimeKnown) : ICommand<Result>, IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsBirthTimeKnown && BirthTime is null)
        {
            yield return new ValidationResult("Birth time is required when it is known.", [nameof(BirthTime)]);
        }
    }
}
