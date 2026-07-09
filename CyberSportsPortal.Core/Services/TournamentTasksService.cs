using CyberSportsPortal.Data.Entities;
using CyberSportsPortal.Data.Model.Enums;
using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CyberSportsPortal.Core.Services;

public class TournamentTasksService
{
    public string GetTournamentStatus(Tournament tournament)
    {
        DateTime currentDateTime = DateTime.Now;
        string tournamentState = null;

        if (currentDateTime < tournament.StartDate)
        {
            tournamentState = "Не начался";
        }
        else if (currentDateTime > tournament.EndDate)
        {
            tournamentState = "Окончен";
        }
        else
        {
            tournamentState = "В процессе";
        }
        return tournamentState;
    }

    public int GetPlayersFromCountryCount(List<Player> players, Country country)
    {
        int playerCount = 0;
        foreach (var player in players)
        {
            if (player.Country == country)
            {
                playerCount++;
            }
        }
        return playerCount;
    }

    public string GetTeamParticipantsNameString(List<string> teamNames)
    {
        string result = string.Join(", ", teamNames);
        return result;
    }

    public int ComparePrizes(string prizeA, string prizeB)
    {
        if (prizeA == prizeB)
            return 0;
        else if (int.Parse(prizeA) > int.Parse(prizeB))
            return 1;
        else
            return -1;
    }

    public Dictionary<int, decimal> GetTournamentVictoryProbabilities(List<TeamWithVictoryProbabilities> teams, Dictionary<int, int> standings)
    {
        return new Dictionary<int, decimal>();
    }
}