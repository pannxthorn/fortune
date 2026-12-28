using System.ComponentModel.DataAnnotations;
using Fortune.Domain.Common;
using Mediator;

namespace Fortune.ArchitectureTests.Samples.Messages;

// Wrong on purpose: without "property:" the attribute sits on the constructor parameter and is never checked.
public sealed record ValidatesParameterCommand([Range(1, 3)] int CardCount) : ICommand<Result<int>>;
