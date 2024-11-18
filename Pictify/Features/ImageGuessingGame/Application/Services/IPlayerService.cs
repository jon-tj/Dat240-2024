using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

public interface IPlayerService{
    public void GuessImageLabel(string guessedLabel, GameContext game);
}