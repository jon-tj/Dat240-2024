using FluentResults;
using MediatR;
using Pictify.Features.Users.Application;

namespace Pictify.Features.Players.Application.Services;

public interface IPlayerFactory{
    public Task<Result<PlayerDto>> CreateHumanPlayer(UserDto user, Guid gameId);
    public Task<Result<PlayerDto>> CreateBotPlayer(Guid gameId, IMediator mediator);
}