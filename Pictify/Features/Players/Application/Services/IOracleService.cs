using FluentResults;

namespace Pictify.Features.Players.Application.Services;

public interface IOracleService{
    
    public void SelectGameImage(Guid imageId);
    public Task<Result> SelectImagePart(Guid imagePartId);
    public void Verify();
}