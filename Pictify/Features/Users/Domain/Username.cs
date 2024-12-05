using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

// TODO: Refactor to make this generic. We can probably use a phantom type for the different validation states.
/// <summary>
/// Represents an unvalidated username that must go through validation before use.
/// </summary>
/// <param name="Value"></param>

public readonly record struct UnvalidatedUsername(string Value);

/// <summary>
/// A validated username
/// </summary>
public readonly record struct Username(string Value)
{ 
    public static Result<Username> Create(string value, IEnumerable<IValidator<UnvalidatedUsername>> validators)
    {
        var unvalidated = new UnvalidatedUsername(value);

        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();

        return failures.Count != 0
            ? Result.Fail<Username>(failures) 
            : Result.Ok(new Username(value));
    }
}