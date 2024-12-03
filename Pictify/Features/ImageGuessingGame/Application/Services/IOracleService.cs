using FluentResults;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

public interface IOracleService{
    
    public void SelectGameImage(Guid imageId);
    public Task<Result> SelectImagePart(Guid imagePartId);
    public void Verify();
}