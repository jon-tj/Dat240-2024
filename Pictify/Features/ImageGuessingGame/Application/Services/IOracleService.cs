using Pictify.Features.ImageGuessingGame.Data;

namespace Pictify.Features.ImageGuessingGame.Application.Services;

interface IOracleService{
    public void SelectGameImage(GameContext game);

    public int SelectImagePart(GameContext game);

    public bool Verify(string userGuess, GameContext game);
}