using Microsoft.EntityFrameworkCore;
using Pictify.Features.ImageGuessingGame.Application.Services;
using Pictify.SharedKernel;

namespace Pictify.Features.ImageGuessingGame.Domain;

public abstract class BasePlayer : BaseEntity<Guid>
{
    public IOracleService? oracleService;
    public IPlayerService? playerService;
    public string Name = "Player";

    protected BasePlayer(string name)
    {
        Name = name;
    }
    protected BasePlayer(){}
}