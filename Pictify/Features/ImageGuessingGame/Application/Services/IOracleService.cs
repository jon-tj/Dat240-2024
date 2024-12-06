using FluentResults;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

public interface IOracleService{
    
    public Task<Guid> SelectGameImage();
    public Task<Guid> SelectImagePart(Guid imageId);
    public void OnBecomeOracle(Guid gameId);
}