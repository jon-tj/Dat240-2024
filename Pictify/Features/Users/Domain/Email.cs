using System.Diagnostics;
using System.Diagnostics.Contracts;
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
public readonly record struct Email
{ 
    public string Value { get; }
    private Email(string value) => Value = value;
    
    
    /// <summary>
    /// Creates a new validated email.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="validators"></param>
    /// <returns></returns>
    public static Result<Email> Create(string value, IEnumerable<IValidator<UnvalidatedEmail>> validators)
    {
        var unvalidated = new UnvalidatedEmail(value);

        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();

        return failures.Count switch
        {
            0 => Result.Ok(new Email(value)),
            _ => Result.Fail<Email>(failures)
        };
    }
    
    
    /// <summary>
    /// This is an escape hatch for when we are sure that the username is valid.
    /// Use of this method should be documented and justified.
    /// Example is when we are creating a username from a database value.
    /// </summary>
    /// <returns></returns>
    [Pure]
    public static Email CreateUnsafe(string value)
    {
        
#if DEBUG
        if (string.IsNullOrWhiteSpace(value))
        {
            Debug.WriteLine("Warning: Creating username with empty/whitespace value");
        }
#endif

        return new Email(value);
    }
}