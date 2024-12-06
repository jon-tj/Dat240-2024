using Microsoft.EntityFrameworkCore;
using Pictify.Features.Players.Application;

namespace Pictify.Features.ImageGuessingGame.Domain;

/// <summary>
/// Represents a player in the game.
/// </summary>
[Owned]
public record PlayerUserIdentity{
    public Guid Id {get; set;}
    public Guid PlayerId { get; set; }
    public Guid UserId { get; set; }
    public PlayerUserIdentity(PlayerDto player){
        PlayerId = player.Id;
        UserId = player.UserId ?? Guid.Empty;
    }
    public PlayerUserIdentity(){}
    public bool IsHuman => PlayerId != Guid.Empty;
}