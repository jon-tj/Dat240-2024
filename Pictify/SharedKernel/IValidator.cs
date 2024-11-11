
using FluentResults;

namespace Pictify.SharedKernel;

public interface IValidator<T>
{
    public Result Validate(T entity);
    public bool ValidatesUpdate() => true;
    public bool ValidatesCreate() => true;
}