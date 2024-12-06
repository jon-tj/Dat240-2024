using MediatR;
using Pictify.Features.Images.Application;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

public class BotOracleService(IMediator mediator):IOracleService{
    IMediator _mediator = mediator;
    public async Task<Guid> SelectGameImage(){
        var img = await _mediator.Send(new GetRandomImages.Request(1));
        if(img.IsFailed){
            Console.WriteLine("Failed to select an image as oracle!!");
            return Guid.Empty;
        }
        return img.Value.First().Id;
    }
    public async Task<Guid> SelectImagePart(Guid imageId){
        var parts = await _mediator.Send(new GetImagePartIds.Request(imageId));
        if(parts.IsFailed){
            Console.WriteLine("Failed get image parts as oracle!!");
            return Guid.Empty;
        }
        Random r = new();
        return parts.Value[r.Next(parts.Value.Count)];
    }
    public async void OnBecomeOracle(Guid gameId){
        var game = await _mediator.Send(new GetGameById.Request(gameId));
        if(game.IsFailed){
            Console.WriteLine("No room found as oracle");
            return;
        }
        await _mediator.Send(new SelectGameImage.Request(gameId, await SelectGameImage()));
    }
}