using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain.Validators;

public class PasswordMinLenValidator : IValidator<UnvalidatedPassword>
{
    private const uint MinLen = 8;
    
    public Result Validate(UnvalidatedPassword password)
    {
        return password.Value.Length < MinLen 
            ? Result.Fail($"Password must be at least {MinLen} characters")
            : Result.Ok();
    }
}