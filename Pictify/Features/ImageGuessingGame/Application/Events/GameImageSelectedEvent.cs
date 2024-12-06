using Pictify.SharedKernel;
namespace Pictify.Features.ImageGuessingGame.Application.Events;
public record GameImageSelectedEvent(Guid GameId, Guid ImageId) : IDomainEvent;