using Pictify.SharedKernel;

namespace Pictify.Features.Users.Application.Events;

public record UserCreatedEvent(UserDto User) : IDomainEvent;