using FluentResults;
using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

public interface IOracleService{
    
    public void SelectGameImage(Guid imageId);
    public Task<Result> SelectImagePart(int imagePartId);
    public void Verify();
}