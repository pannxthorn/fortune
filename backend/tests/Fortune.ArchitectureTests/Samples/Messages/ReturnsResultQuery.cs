using Fortune.Domain.Common;
using Mediator;

namespace Fortune.ArchitectureTests.Samples.Messages;

public sealed record ReturnsResultQuery : IQuery<Result>;
