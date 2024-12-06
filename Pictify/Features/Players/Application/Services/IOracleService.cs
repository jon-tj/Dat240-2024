using FluentResults;

namespace Pictify.Features.Players.Application.Services;

public interface IOracleService{
    
    public Task<Guid> SelectGameImage();
    public Task<Guid> SelectImagePart(Guid imageId);
    public void OnBecomeOracle(Guid gameId, Guid playerId);
}