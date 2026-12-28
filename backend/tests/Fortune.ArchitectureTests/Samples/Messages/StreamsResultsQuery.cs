using Fortune.Domain.Common;
using Mediator;

namespace Fortune.ArchitectureTests.Samples.Messages;

public sealed record StreamsResultsQuery : IStreamQuery<Result<int>>;
