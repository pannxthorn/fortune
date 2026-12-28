using System.ComponentModel.DataAnnotations;
using Fortune.Domain.Common;
using Mediator;

namespace Fortune.ArchitectureTests.Samples.Messages;

public sealed record ReturnsResultOfTCommand([property: Range(1, 3)] int CardCount) : ICommand<Result<int>>;
