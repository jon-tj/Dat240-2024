using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain.Validators;

public class UsernameMinLenValidator : IValidator<UnvalidatedUsername> 
{
    private const uint MinLen = 3;

    public Result Validate(UnvalidatedUsername entity)
    {
        return entity.Value.Length < MinLen
            ? Result.Fail($"Username must be at least {MinLen} characters")
            : Result.Ok();
    }
}