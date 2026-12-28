using Fortune.Domain.Common;
using Mediator;

namespace Fortune.Application.Tests.Common.Behaviors;

public sealed class SaveSampleBirthTimeHandler : ICommandHandler<SaveSampleBirthTimeCommand, Result>
{
    public ValueTask<Result> Handle(SaveSampleBirthTimeCommand command, CancellationToken cancellationToken) =>
        ValueTask.FromResult(Result.Ok());
}
