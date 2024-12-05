using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain.Validators;

public class PasswordDigitValidator : IValidator<UnvalidatedPassword>
{
    public Result Validate(UnvalidatedPassword password)
    {
        return password.Value.Any(char.IsDigit)
            ? Result.Ok()
            : Result.Fail("Password must contain at least one number");
    }
}