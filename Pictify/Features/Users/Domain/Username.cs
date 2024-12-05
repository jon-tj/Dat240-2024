using System.Diagnostics;
using System.Diagnostics.Contracts;
using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain;

/// <summary>
/// Represents an unvalidated username that must go through validation before use.
/// </summary>
/// <param name="Value"></param>

public readonly record struct UnvalidatedUsername(string Value);

/// <summary>
/// A validated username
/// </summary>
public readonly record struct Username
{
    public string Value { get; }

    private Username(string value) => Value = value;

    /// <summary>
    /// Creates a new validated username.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="validators"></param>
    /// <returns></returns>
    [Pure]
    public static Result<Username> Create(string value, IEnumerable<IValidator<UnvalidatedUsername>> validators)
    {
        Debug.Assert(validators != null, "Validators cannot be null");

        var unvalidated = new UnvalidatedUsername(value);
        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();
        
        return failures.Count switch
        {
            0 => Result.Ok(new Username(value)),
            _ => Result.Fail<Username>(failures)
        };
    }

    /// <summary>
    /// This is an escape hatch for when we are sure that the username is valid.
    /// Use of this method should be documented and justified.
    /// Example is when we are creating a username from a database value.
    /// </summary>
    /// <returns></returns>
    [Pure]
    public static Username CreateUnsafe(string value)
    {
        
#if DEBUG
        if (string.IsNullOrWhiteSpace(value))
        {
            Debug.WriteLine("Warning: Creating username with empty/whitespace value");
        }
#endif

        return new Username(value);
    }

}