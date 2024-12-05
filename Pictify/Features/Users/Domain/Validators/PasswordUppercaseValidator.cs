using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain.Validators;

public class PasswordUppercaseValidator : IValidator<UnvalidatedPassword>
{
    public Result Validate(UnvalidatedPassword password)
    {
        return password.Value.Any(char.IsUpper)
            ? Result.Ok()
            : Result.Fail("Password must contain at least one uppercase letter");
    }
}