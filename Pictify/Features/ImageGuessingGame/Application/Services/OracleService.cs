using FluentResults;
using MediatR;
using Pictify.Features.ImageGuessingGame.Domain;
using Pictify.Features.Images.Application.Services;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

class OracleService(Game game, Mediator mediator) : IOracleService
{
    private Mediator _mediator = mediator;
    private Game _game = game;

    public void SelectGameImage(Guid imageId)
    {
        _game.AddGameImage(imageId);
    }

    public async Task<Result> SelectImagePart(Guid imagePartId)
    {
        if(_game.CurrentImageId is null) return Result.Fail("No image no choose from!");
        var results = await _mediator.Send(new GetImageById.Request((Guid)_game.CurrentImageId));

        if(!results.IsSuccess){
            Console.WriteLine("Warning: Could not find image referenced by game!");
            return Result.Fail("Could not find image referenced by game!");
        }
        _game.AddImagePart(imagePartId);

        return Result.Ok();
    }

    public void Verify()
    {
    }
}