using CyberSportsPortal.Data.Model.Views;
using System.Collections.Generic;

namespace CyberSportsPortal.Core.Services;

public class PlayerTasksService
{
    public List<PlayerView> FilterPlayers(List<PlayerView> players, string filter)
    {
        var result = new List<PlayerView>();

        foreach (var player in players)
        {
            string playerNickname = player.NickName.ToLower();

            if (playerNickname.Contains(filter.ToLower()))
            {
                result.Add(player);
            }
        }

        foreach (var player in players)
        {
            string playerFullName = player.CombinedName;

            if (playerFullName.Contains(filter))
            {
                result.Add(player);
            }
        }
        return result;
    }
}