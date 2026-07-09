using CyberSportsPortal.Data;
using CyberSportsPortal.Data.Model.Views;
using System.Collections.Generic;
using System.Linq;

namespace CyberSportsPortal.Core.Services;

public class TeamTasksService(CyberSportsContext context)
{
    private readonly CyberSportsContext _context = context;

    public int GetTeamIncomeForYear(int teamId, int year)
    {
        var team = _context.Teams.First(x => x.Id == teamId);
        int yearIncome = 0;

        foreach (var result in team.TeamTournamentResults)
        {
            if(result.Tournament.StartDate.Year == year)
            {
                var prize = result.Tournament.TournamentPrizes.FirstOrDefault(x => x.Place == result.Place);
                if (prize != null)
                {
                    yearIncome += prize.Prize;
                }
            }
        }
        return yearIncome;
    }

    public List<RatingView> GetNewRatings(List<MatchHistoryView> matches, List<RatingView> oldRatings)
    {
        return oldRatings;
    }
}