using Pictify.SharedKernel;

namespace Pictify.Features.Images.Domain;

public record ImageProcessedEvent(Guid ImageId) : IDomainEvent;