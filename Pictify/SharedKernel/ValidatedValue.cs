using FluentResults;

namespace Pictify.SharedKernel;

// TODO: This is a work in progress
public interface Validated { }
public interface Unvalidated { }

public interface IValidatable<T, TState> 
{
    T Value { get; }
}

public interface ICreateValidatable<in T, out TSelf>
    where TSelf : struct, IValidatable<T, Unvalidated>, IValidatable<T, Validated>
{    
    static abstract TSelf FromValue(T value);
}

public struct Validatable<T>
{
    public static Result<IValidatable<T, Validated>> Create<TValue>(
        T value,
        IEnumerable<IValidator<IValidatable<T, Unvalidated>>> validators)
        where TValue : struct, IValidatable<T, Unvalidated>, IValidatable<T, Validated>, ICreateValidatable<T, TValue>
    {
        var unvalidated = TValue.FromValue(value);
        
        var failures = validators
            .Select(v => v.Validate(unvalidated))
            .Where(result => result.IsFailed)
            .SelectMany(result => result.Errors)
            .ToList();

        return failures.Any()
            ? Result.Fail<IValidatable<T, Validated>>(failures)
            : Result.Ok((IValidatable<T, Validated>)TValue.FromValue(value));
    }
}

