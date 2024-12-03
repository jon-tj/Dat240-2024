using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pictify.Features.Leaderboard.Application;

namespace Pictify.Web.Pages;
public class LeaderboardViewModel
{
    public Guid UserId { get; set; }
    public string Username { get; set; }
    public int Score { get; set; }
    public int Rank { get; set; }
}

public class Leaderboard(IMediator mediator) : PageModel
{
    public List<LeaderboardViewModel> LeaderboardEntries { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var result = await mediator.Send(new GetTop10.Request());
        
        if (result.IsSuccess)
        {
            LeaderboardEntries = result.Value
                .Select(entry => new LeaderboardViewModel
                {
                    UserId = entry.UserId,
                    Username = entry.Username,
                    Score = entry.Score,
                    Rank = entry.Rank
                })
                .ToList();
        }
        else
        {
            LeaderboardEntries = [];
        }
    }
}