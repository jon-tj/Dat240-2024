using System;
using Pictify.SharedKernel;

namespace Pictify.Features.Users.Domain
{
    public record UserCreatedEvent(User User) : IDomainEvent;

    public class User : IdentityBaseEntity
    {
        public User() : base()
        {
            RegisterDate = DateTime.UtcNow;
            AddUserCreatedEvent(); 
        }

        public User(string userName, string passwordHash, string email) : this() 
        {
            UserName = userName;  
            Email = email;
            PasswordHash = passwordHash;
        }

        public DateTime RegisterDate { get; init; }

        private void AddUserCreatedEvent() //test
        {
            var userCreatedEvent = new UserCreatedEvent(this);
            AddDomainEvent(userCreatedEvent);  // Adds the event once
        }
    }
}
