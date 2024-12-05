using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

/// <summary>
/// Represents an unvalidated password that must go through validation before use
/// </summary>
/// <param name="Value"></param>
public readonly record struct UnvalidatedPassword(string Value);

/// <summary>
/// A raw and validated password that can be hashed.
/// </summary>
public readonly record struct RawPassword(string Value)
{
    
    public static Result<RawPassword> Create(string value, IEnumerable<IValidator<UnvalidatedPassword>> validators)
    {
        var unvalidated = new UnvalidatedPassword(value);

        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();

        return failures.Count != 0
            ? Result.Fail<RawPassword>(failures) 
            : Result.Ok(new RawPassword(value));
    }
}