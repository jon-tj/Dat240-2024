using Pictify.Features.ImageGuessingGame.Application;

namespace Pictify.Features.Players.Application.Services;

public interface IPlayerService{
    public void GuessImageLabel(string guessedLabel, GameDto game);
}