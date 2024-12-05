using FluentResults;
using MediatR;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Application;

public class Register
{
    public record Request(string Username, string Email, string Password) : IRequest<Result>;
    
    public class Handler : IRequestHandler<Request, Result>
    {
        private readonly UserContext _db;
        private readonly IEnumerable<IValidator<UnvalidatedUsername>> _usernameValidators;
        private readonly IEnumerable<IValidator<UnvalidatedPassword>> _passwordValidators;
        private readonly IEnumerable<IValidator<UnvalidatedEmail>> _emailValidators;
    
        public Handler(
            UserContext db, 
            IEnumerable<IValidator<UnvalidatedUsername>> usernameValidators, 
            IEnumerable<IValidator<UnvalidatedPassword>> passwordValidators,
            IEnumerable<IValidator<UnvalidatedEmail>> emailValidators)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _usernameValidators = usernameValidators ?? throw new ArgumentNullException(nameof(usernameValidators));
            _passwordValidators = passwordValidators ?? throw new ArgumentNullException(nameof(passwordValidators));
            _emailValidators = emailValidators ?? throw new ArgumentNullException(nameof(emailValidators));
        }
        
        
        public async Task<Result> Handle(Request request, CancellationToken cancellationToken)
        {
            var usernameResult = Username.Create(request.Username, _usernameValidators);
            var passwordResult = RawPassword.Create(request.Password, _passwordValidators);
            var emailResult = Email.Create(request.Email, _emailValidators);
            
            var result = Result.Merge(usernameResult, passwordResult, emailResult);
            if (result.IsFailed) return result;
            
            var user = User.Create(usernameResult.Value, passwordResult.Value, emailResult.Value);
        
            _db.Users.Add(user);
            await _db.SaveChangesAsync(cancellationToken);
        
            return Result.Ok();
        }
    }
}