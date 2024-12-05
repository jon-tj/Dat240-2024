using FluentResults;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain.Validators;

public class EmailAtValidator : IValidator<UnvalidatedEmail> 
{
    public Result Validate(UnvalidatedEmail email)
    {
        return email.Value.Contains('@') switch
        {
            true => Result.Ok(),
            false => Result.Fail("Email must contain @")
        };
    }
    
}