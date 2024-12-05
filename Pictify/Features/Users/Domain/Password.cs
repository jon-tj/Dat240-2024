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
public readonly record struct RawPassword
{
    public string Value { get; }
    
    private RawPassword(string value) => Value = value;
    
    public static Result<RawPassword> Create(string value, IEnumerable<IValidator<UnvalidatedPassword>> validators)
    {
        var unvalidated = new UnvalidatedPassword(value);

        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();

        return failures.Count switch
        {
            0 => Result.Ok(new RawPassword(value)),
            _ => Result.Fail<RawPassword>(failures)
        };
    }
    
    /// <summary>
    /// Prevent logging the raw password accidentally
    /// </summary>
    /// <returns></returns>
    public override string ToString() => "********";
}

public readonly record struct HashedPassword
{
    internal string Value { get; }
    private HashedPassword(string value) => Value = value;
    
    public static HashedPassword Create(RawPassword rawPassword)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(rawPassword.Value);
        return new HashedPassword(hash);
    }
    
    /// <summary>
    /// This is an escape hatch for when we are sure that the password is valid.
    /// For example, when we are creating a password from a database value.
    /// </summary>
    /// <param name="hash"></param>
    /// <returns></returns>
    public static HashedPassword CreateUnsafe(string hash)
    {
        return new HashedPassword(hash);
    }
    
    public bool Verify(RawPassword rawPassword)
    {
        return BCrypt.Net.BCrypt.Verify(rawPassword.Value, Value);
    }
    
    /// <summary>
    /// Prevent logging the raw password accidentally
    /// </summary>
    /// <returns></returns>
    public override string ToString() => "********";
}