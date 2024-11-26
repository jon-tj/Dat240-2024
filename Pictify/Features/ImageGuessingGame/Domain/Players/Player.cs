using Pictify.Features.ImageGuessingGame.Application.Services;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain.Players;

public abstract class BasePlayer : BaseEntity<Guid>
{
    public IOracleService? OracleService;
    public IPlayerService? PlayerService;
    public string Name = "Player";

    protected BasePlayer(string name)
    {
        Name = name;
    }
    protected BasePlayer(){}
}