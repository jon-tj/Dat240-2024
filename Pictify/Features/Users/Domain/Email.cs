using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

/// <summary>
/// Represents an unvalidated email that must go through validation before use
/// </summary>
/// <param name="Value"></param>
public readonly record struct UnvalidatedEmail(string Value);

/// <summary>
/// A validated email
/// </summary>
public readonly record struct Email(string Value)
{ 
    public static Result<Email> Create(string value, IEnumerable<IValidator<UnvalidatedEmail>> validators)
    {
        var unvalidated = new UnvalidatedEmail(value);

        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();

        return failures.Count != 0
            ? Result.Fail<Email>(failures) 
            : Result.Ok(new Email(value));
    }
}