using System;
using Pictify.SharedKernel;
using System.ComponentModel.DataAnnotations;

namespace Pictify.Features.Users.Domain
{
    public record UserCreatedEvent(User User) : IDomainEvent;

    public class User : IdentityBaseEntity
    {    
        public User() {}
       
        public User(string username, string passwordHash, string email)
        {
            UserName = username;
            PasswordHash = passwordHash;
            Email = email;
            var userCreated = new UserCreatedEvent(this);
            AddDomainEvent(userCreated);
        }
        
        public DateTime RegisterDate { get; init; } = DateTime.UtcNow;
    }

}
