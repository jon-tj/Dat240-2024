using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain.Validators;

public class PasswordLowercaseValidator : IValidator<UnvalidatedPassword>
{
    public Result Validate(UnvalidatedPassword password)
    {
        return password.Value.Any(char.IsLower)
            ? Result.Ok()
            : Result.Fail("Password must contain at least one lowercase letter");
    }
}