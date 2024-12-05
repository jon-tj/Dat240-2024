
using FluentResults;

namespace Pictify.SharedKernel;

public interface IValidator<in T>
{
    public Result Validate(T entity);
}