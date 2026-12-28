using Fortune.Domain.Common;
using Mediator;

namespace Fortune.Application.Tests.Common.Behaviors;

public sealed class DrawSampleCardsHandler : ICommandHandler<DrawSampleCardsCommand, Result<int>>
{
    public int Calls { get; private set; }

    public ValueTask<Result<int>> Handle(DrawSampleCardsCommand command, CancellationToken cancellationToken)
    {
        Calls++;
        return ValueTask.FromResult(Result.Ok(command.CardCount));
    }
}
